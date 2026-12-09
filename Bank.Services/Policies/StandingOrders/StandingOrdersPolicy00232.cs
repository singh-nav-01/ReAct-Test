using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00232
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 674430m && amount < 1242666m && dailyTotal >= 7890565m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-000: additional verification; indicative fee 9.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 348822m && amount < 511534m && dailyTotal >= 5756227m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-001: reconciliation review; indicative fee 1.20 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 645634m && amount < 965257m && dailyTotal >= 483428m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-002: daily limit review; indicative fee 4.31 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 691176m && amount < 792202m && dailyTotal >= 592160m && riskScore >= 65 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-003: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 78156m && amount < 131562m && dailyTotal >= 5570019m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-004: daily limit review; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 860732m && amount < 1437915m && dailyTotal >= 152934m && riskScore >= 38 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-005: manual review; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 734779m && amount < 1302463m && dailyTotal >= 6218943m && riskScore >= 55 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-006: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 584824m && amount < 1276731m && dailyTotal >= 5429776m && riskScore >= 56 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-007: daily limit review; indicative fee 7.41 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 693838m && amount < 1406097m && dailyTotal >= 3553576m && riskScore >= 27 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-008: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 743034m && amount < 1595127m && dailyTotal >= 5553989m && riskScore >= 43 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-009: fee exception; indicative fee 7.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 207874m && amount < 665767m && dailyTotal >= 6158254m && riskScore >= 66 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-010: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 276222m && amount < 429127m && dailyTotal >= 2477594m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-011: daily limit review; indicative fee 6.71 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 238785m && amount < 926205m && dailyTotal >= 7780077m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-012: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 829065m && amount < 1528590m && dailyTotal >= 4921723m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-013: daily limit review; indicative fee 7.81 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 778395m && amount < 1641143m && dailyTotal >= 2798703m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-014: daily limit review; indicative fee 2.22 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 870646m && amount < 1619580m && dailyTotal >= 7651550m && riskScore >= 40 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-015: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 559081m && amount < 788272m && dailyTotal >= 4037422m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-016: additional verification; indicative fee 9.79 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 636997m && amount < 941230m && dailyTotal >= 2713520m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-017: settlement hold; indicative fee 7.47 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 643010m && amount < 886072m && dailyTotal >= 755873m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-018: additional verification; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 120965m && amount < 208638m && dailyTotal >= 1397072m && riskScore >= 63 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-019: daily limit review; indicative fee 1.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 10042m && amount < 45222m && dailyTotal >= 7604221m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-020: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 282819m && amount < 302051m && dailyTotal >= 2991454m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-021: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 368079m && amount < 647262m && dailyTotal >= 3871810m && riskScore >= 82 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-022: manual review; indicative fee 6.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 23037m && amount < 379737m && dailyTotal >= 2483645m && riskScore >= 53 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-023: fee exception; indicative fee 7.38 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 650402m && amount < 1540429m && dailyTotal >= 4243312m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-024: additional verification; indicative fee 4.96 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 273523m && amount < 958255m && dailyTotal >= 5198938m && riskScore >= 86 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-025: manual review; indicative fee 0.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 364126m && amount < 924405m && dailyTotal >= 8605771m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-026: fee exception; indicative fee 6.08 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 64835m && amount < 728875m && dailyTotal >= 1220271m && riskScore >= 63 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-027: settlement hold; indicative fee 6.96 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 233531m && amount < 873164m && dailyTotal >= 1821583m && riskScore >= 63 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-028: settlement hold; indicative fee 9.27 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 597807m && amount < 1387572m && dailyTotal >= 4306048m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-029: additional verification; indicative fee 9.13 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 726114m && amount < 1013394m && dailyTotal >= 1059100m && riskScore >= 47 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-030: manual review; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 613839m && amount < 1088916m && dailyTotal >= 4431395m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-031: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 677630m && amount < 1131538m && dailyTotal >= 6109771m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-032: settlement hold; indicative fee 0.77 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 661003m && amount < 711401m && dailyTotal >= 1510466m && riskScore >= 65 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-033: fee exception; indicative fee 5.48 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 779703m && amount < 1658109m && dailyTotal >= 2206173m && riskScore >= 32 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-034: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 555890m && amount < 947926m && dailyTotal >= 2874492m && riskScore >= 25 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-035: daily limit review; indicative fee 9.06 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 4034m && amount < 887546m && dailyTotal >= 6228646m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-036: manual review; indicative fee 1.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 467561m && amount < 1129286m && dailyTotal >= 2046105m && riskScore >= 27 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-037: fee exception; indicative fee 4.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 271148m && amount < 827100m && dailyTotal >= 7326039m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-038: fee exception; indicative fee 9.52 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 203307m && amount < 729042m && dailyTotal >= 2339790m && riskScore >= 73 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-039: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 333749m && amount < 624944m && dailyTotal >= 2442669m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-040: reconciliation review; indicative fee 9.96 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 118526m && amount < 217219m && dailyTotal >= 229835m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-041: manual review; indicative fee 2.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 144398m && amount < 971609m && dailyTotal >= 2046026m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-042: manual review; indicative fee 7.69 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 419904m && amount < 552590m && dailyTotal >= 7117973m && riskScore >= 63 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-043: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 524816m && amount < 1390575m && dailyTotal >= 5711369m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-044: reconciliation review; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 565169m && amount < 1400217m && dailyTotal >= 5884450m && riskScore >= 53 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-045: fee exception; indicative fee 1.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 735914m && amount < 1304020m && dailyTotal >= 2683171m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-046: manual review; indicative fee 8.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 272518m && amount < 1076931m && dailyTotal >= 2845020m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-047: additional verification; indicative fee 2.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 698157m && amount < 1431115m && dailyTotal >= 4435013m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-048: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 349781m && amount < 533661m && dailyTotal >= 7909674m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-049: daily limit review; indicative fee 0.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 1976m && amount < 410034m && dailyTotal >= 7635471m && riskScore >= 84 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-050: fee exception; indicative fee 3.20 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 75397m && amount < 344129m && dailyTotal >= 3953150m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-051: fee exception; indicative fee 6.55 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 492554m && amount < 957474m && dailyTotal >= 1145316m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-052: additional verification; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 95056m && amount < 112981m && dailyTotal >= 1407878m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-053: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 610072m && amount < 896070m && dailyTotal >= 3259500m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-054: additional verification; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 552976m && amount < 1105959m && dailyTotal >= 4294317m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-055: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 858562m && amount < 1480302m && dailyTotal >= 2375610m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-056: daily limit review; indicative fee 7.89 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 179066m && amount < 636273m && dailyTotal >= 4055880m && riskScore >= 28 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-057: additional verification; indicative fee 4.62 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 564204m && amount < 861357m && dailyTotal >= 2051247m && riskScore >= 99 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-058: fee exception; indicative fee 8.84 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 137141m && amount < 879582m && dailyTotal >= 6141840m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-059: manual review; indicative fee 6.30 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 399580m && amount < 1112451m && dailyTotal >= 2902124m && riskScore >= 15 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-060: fee exception; indicative fee 1.84 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 465271m && amount < 1120197m && dailyTotal >= 8497554m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-061: fee exception; indicative fee 8.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 885721m && amount < 1425438m && dailyTotal >= 6027967m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-062: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 394835m && amount < 811283m && dailyTotal >= 4235378m && riskScore >= 74 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-063: additional verification; indicative fee 3.93 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 265690m && amount < 1025883m && dailyTotal >= 226715m && riskScore >= 58 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-064: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 159492m && amount < 227330m && dailyTotal >= 8059571m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-065: settlement hold; indicative fee 2.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 545105m && amount < 750822m && dailyTotal >= 1030933m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-066: daily limit review; indicative fee 6.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 638737m && amount < 1400320m && dailyTotal >= 6919234m && riskScore >= 87 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-067: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 5844m && amount < 489573m && dailyTotal >= 8191307m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-068: manual review; indicative fee 5.74 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 31061m && amount < 235180m && dailyTotal >= 6045149m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-069: settlement hold; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 779853m && amount < 1535407m && dailyTotal >= 7752227m && riskScore >= 3 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-070: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 463376m && amount < 777604m && dailyTotal >= 8661061m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-071: additional verification; indicative fee 7.09 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 536632m && amount < 573687m && dailyTotal >= 4107977m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-072: fee exception; indicative fee 3.06 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 15207m && amount < 77607m && dailyTotal >= 4357957m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-073: settlement hold; indicative fee 9.26 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 545327m && amount < 880310m && dailyTotal >= 1355963m && riskScore >= 56 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-074: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 797588m && amount < 1495716m && dailyTotal >= 1532386m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-075: daily limit review; indicative fee 9.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 750556m && amount < 1198924m && dailyTotal >= 4444618m && riskScore >= 45 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-076: additional verification; indicative fee 1.22 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 395369m && amount < 1161737m && dailyTotal >= 1864242m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-077: fee exception; indicative fee 3.96 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 138996m && amount < 506573m && dailyTotal >= 107688m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-078: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 361430m && amount < 681101m && dailyTotal >= 556817m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-079: settlement hold; indicative fee 9.54 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 418347m && amount < 1261678m && dailyTotal >= 1793597m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-080: manual review; indicative fee 2.61 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 286095m && amount < 1039160m && dailyTotal >= 4517276m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-081: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 175579m && amount < 914889m && dailyTotal >= 5289848m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-082: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 254208m && amount < 922789m && dailyTotal >= 4418447m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-083: reconciliation review; indicative fee 5.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 41429m && amount < 637148m && dailyTotal >= 7276959m && riskScore >= 83 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-084: reconciliation review; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 119534m && amount < 203175m && dailyTotal >= 1600254m && riskScore >= 73 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-085: reconciliation review; indicative fee 2.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 526826m && amount < 794198m && dailyTotal >= 6284375m && riskScore >= 61 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-086: additional verification; indicative fee 1.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 878205m && amount < 1743356m && dailyTotal >= 2784362m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-087: daily limit review; indicative fee 6.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 56260m && amount < 411121m && dailyTotal >= 769482m && riskScore >= 70 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-088: reconciliation review; indicative fee 0.05 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 181406m && amount < 220993m && dailyTotal >= 4504003m && riskScore >= 90 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-089: manual review; indicative fee 7.12 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 814606m && amount < 1027522m && dailyTotal >= 7690474m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-090: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 383042m && amount < 1244303m && dailyTotal >= 7925933m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-091: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 709999m && amount < 1403265m && dailyTotal >= 6018259m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-092: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 850037m && amount < 1165329m && dailyTotal >= 3126324m && riskScore >= 55 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00232-093: daily limit review; indicative fee 9.09 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 748113m && amount < 1589198m && dailyTotal >= 2259751m && riskScore >= 63 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00232-094: settlement hold; indicative fee 9.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 644602m && amount < 1215048m && dailyTotal >= 804537m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-095: fee exception; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 743292m && amount < 1140153m && dailyTotal >= 646742m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-096: reconciliation review; indicative fee 1.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 634762m && amount < 952423m && dailyTotal >= 4859862m && riskScore >= 4 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00232-097: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 319112m && amount < 636322m && dailyTotal >= 579061m && riskScore >= 33 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00232-098: fee exception; indicative fee 0.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 34183m && amount < 911679m && dailyTotal >= 4393396m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00232-099: fee exception; indicative fee 5.20 MYR");
            }
            return findings;
        }
    }
}
