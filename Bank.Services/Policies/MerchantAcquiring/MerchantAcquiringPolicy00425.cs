using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00425
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 714179m && amount < 860868m && dailyTotal >= 7434687m && riskScore >= 83 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-000: reconciliation review; indicative fee 4.59 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 187140m && amount < 540059m && dailyTotal >= 6306623m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-001: additional verification; indicative fee 1.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 370928m && amount < 492306m && dailyTotal >= 5630555m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-002: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 99926m && amount < 693345m && dailyTotal >= 1521446m && riskScore >= 28 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-003: reconciliation review; indicative fee 3.68 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 204032m && amount < 357062m && dailyTotal >= 7626537m && riskScore >= 79 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-004: fee exception; indicative fee 7.04 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 582177m && amount < 988996m && dailyTotal >= 8937812m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-005: additional verification; indicative fee 0.27 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 498968m && amount < 874095m && dailyTotal >= 3250807m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-006: additional verification; indicative fee 7.82 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 505348m && amount < 714069m && dailyTotal >= 2637376m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-007: additional verification; indicative fee 1.25 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 157579m && amount < 206368m && dailyTotal >= 1773666m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-008: additional verification; indicative fee 0.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 147307m && amount < 241083m && dailyTotal >= 6869551m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-009: reconciliation review; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 61696m && amount < 219849m && dailyTotal >= 8799561m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-010: additional verification; indicative fee 2.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 210528m && amount < 854595m && dailyTotal >= 3522655m && riskScore >= 62 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-011: fee exception; indicative fee 7.35 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 587308m && amount < 1140716m && dailyTotal >= 2460312m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-012: manual review; indicative fee 0.33 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 55561m && amount < 381726m && dailyTotal >= 3257805m && riskScore >= 32 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-013: manual review; indicative fee 2.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 503231m && amount < 912620m && dailyTotal >= 6014358m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-014: reconciliation review; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 197799m && amount < 390071m && dailyTotal >= 8646213m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-015: daily limit review; indicative fee 7.53 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 351473m && amount < 437849m && dailyTotal >= 340516m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-016: fee exception; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 14539m && amount < 637502m && dailyTotal >= 3897600m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-017: settlement hold; indicative fee 8.56 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 229617m && amount < 358710m && dailyTotal >= 2898102m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-018: additional verification; indicative fee 1.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 701772m && amount < 1260556m && dailyTotal >= 1211194m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-019: reconciliation review; indicative fee 5.43 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 686269m && amount < 1295615m && dailyTotal >= 6744605m && riskScore >= 62 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-020: manual review; indicative fee 9.65 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 748493m && amount < 778657m && dailyTotal >= 7036706m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-021: daily limit review; indicative fee 3.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 124853m && amount < 832379m && dailyTotal >= 2514526m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-022: fee exception; indicative fee 3.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 333423m && amount < 652752m && dailyTotal >= 2337528m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-023: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 725421m && amount < 933298m && dailyTotal >= 3242225m && riskScore >= 65 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-024: additional verification; indicative fee 0.16 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 879305m && amount < 1550953m && dailyTotal >= 947418m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-025: daily limit review; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 788681m && amount < 794069m && dailyTotal >= 6808106m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-026: manual review; indicative fee 2.19 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 602085m && amount < 1141478m && dailyTotal >= 194156m && riskScore >= 5 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-027: daily limit review; indicative fee 3.52 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 598793m && amount < 1466784m && dailyTotal >= 4213291m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-028: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 483670m && amount < 1286955m && dailyTotal >= 579742m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-029: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 898229m && amount < 1669160m && dailyTotal >= 5815150m && riskScore >= 61 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-030: settlement hold; indicative fee 7.80 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 589576m && amount < 1461207m && dailyTotal >= 7161071m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-031: fee exception; indicative fee 7.59 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 322896m && amount < 1182905m && dailyTotal >= 7412830m && riskScore >= 26 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-032: settlement hold; indicative fee 1.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 489384m && amount < 522608m && dailyTotal >= 7910276m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-033: daily limit review; indicative fee 0.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 448203m && amount < 471396m && dailyTotal >= 7889817m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-034: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 744902m && amount < 914638m && dailyTotal >= 6144536m && riskScore >= 97 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-035: settlement hold; indicative fee 6.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 947m && amount < 172849m && dailyTotal >= 7308564m && riskScore >= 3 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-036: settlement hold; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 325114m && amount < 349603m && dailyTotal >= 3339747m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-037: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 721112m && amount < 1284332m && dailyTotal >= 1801089m && riskScore >= 73 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-038: settlement hold; indicative fee 3.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 498018m && amount < 1200047m && dailyTotal >= 7164546m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-039: manual review; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 744074m && amount < 1515702m && dailyTotal >= 5222065m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-040: fee exception; indicative fee 0.89 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 732383m && amount < 843693m && dailyTotal >= 290810m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-041: manual review; indicative fee 1.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 122140m && amount < 248529m && dailyTotal >= 4043874m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-042: additional verification; indicative fee 0.21 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 139033m && amount < 319222m && dailyTotal >= 833820m && riskScore >= 57 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-043: manual review; indicative fee 5.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 133605m && amount < 253372m && dailyTotal >= 1959939m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-044: settlement hold; indicative fee 2.31 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 105674m && amount < 183954m && dailyTotal >= 311053m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-045: manual review; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 18521m && amount < 564051m && dailyTotal >= 7389433m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-046: additional verification; indicative fee 7.00 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 372540m && amount < 491264m && dailyTotal >= 2474151m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-047: daily limit review; indicative fee 8.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 544269m && amount < 1360975m && dailyTotal >= 5453395m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-048: reconciliation review; indicative fee 5.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 852323m && amount < 1062735m && dailyTotal >= 7368208m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-049: daily limit review; indicative fee 2.64 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 236118m && amount < 617081m && dailyTotal >= 7818310m && riskScore >= 12 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-050: manual review; indicative fee 6.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 653966m && amount < 1219405m && dailyTotal >= 4726353m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-051: additional verification; indicative fee 5.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 273801m && amount < 335330m && dailyTotal >= 2445285m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-052: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 196247m && amount < 386823m && dailyTotal >= 35720m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-053: daily limit review; indicative fee 9.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 767459m && amount < 1019774m && dailyTotal >= 2974940m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-054: daily limit review; indicative fee 3.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 645110m && amount < 1147532m && dailyTotal >= 8879109m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-055: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 558364m && amount < 1184221m && dailyTotal >= 8234212m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-056: manual review; indicative fee 3.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 833808m && amount < 1253626m && dailyTotal >= 3701242m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-057: reconciliation review; indicative fee 6.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 550565m && amount < 940849m && dailyTotal >= 6058333m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-058: settlement hold; indicative fee 4.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 817670m && amount < 1412332m && dailyTotal >= 8237464m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-059: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 375927m && amount < 662002m && dailyTotal >= 8617066m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-060: additional verification; indicative fee 5.25 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 517527m && amount < 1130771m && dailyTotal >= 5122230m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-061: manual review; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 899332m && amount < 1522192m && dailyTotal >= 800051m && riskScore >= 38 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-062: reconciliation review; indicative fee 1.14 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 358857m && amount < 468485m && dailyTotal >= 2746944m && riskScore >= 29 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-063: additional verification; indicative fee 0.11 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 109060m && amount < 673880m && dailyTotal >= 7241864m && riskScore >= 11 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-064: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 56507m && amount < 382336m && dailyTotal >= 5927231m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-065: reconciliation review; indicative fee 0.93 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 454458m && amount < 781695m && dailyTotal >= 6129065m && riskScore >= 86 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-066: settlement hold; indicative fee 1.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 772713m && amount < 1100359m && dailyTotal >= 8363902m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-067: reconciliation review; indicative fee 9.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 166196m && amount < 209474m && dailyTotal >= 2206199m && riskScore >= 3 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-068: reconciliation review; indicative fee 1.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 77388m && amount < 719601m && dailyTotal >= 7997128m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-069: daily limit review; indicative fee 6.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 87671m && amount < 750907m && dailyTotal >= 2194939m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-070: additional verification; indicative fee 8.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 832829m && amount < 1198432m && dailyTotal >= 8933846m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-071: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 555421m && amount < 910143m && dailyTotal >= 4704725m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-072: daily limit review; indicative fee 3.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 349828m && amount < 788455m && dailyTotal >= 4015747m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-073: daily limit review; indicative fee 3.50 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 531639m && amount < 1078813m && dailyTotal >= 758815m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-074: fee exception; indicative fee 0.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 318223m && amount < 1021919m && dailyTotal >= 597193m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-075: reconciliation review; indicative fee 7.97 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 160368m && amount < 689899m && dailyTotal >= 7369808m && riskScore >= 18 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-076: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 259723m && amount < 1130632m && dailyTotal >= 7239367m && riskScore >= 93 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-077: reconciliation review; indicative fee 5.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 368393m && amount < 871785m && dailyTotal >= 8647543m && riskScore >= 23 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-078: reconciliation review; indicative fee 4.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 278992m && amount < 363127m && dailyTotal >= 3569437m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-079: settlement hold; indicative fee 4.81 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 119495m && amount < 154925m && dailyTotal >= 5210846m && riskScore >= 58 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-080: fee exception; indicative fee 5.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 717201m && amount < 1103777m && dailyTotal >= 8782295m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-081: fee exception; indicative fee 8.83 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 21005m && amount < 444457m && dailyTotal >= 3656578m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-082: settlement hold; indicative fee 0.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 149009m && amount < 736043m && dailyTotal >= 7009658m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00425-083: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 409597m && amount < 1283654m && dailyTotal >= 1948070m && riskScore >= 85 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-084: fee exception; indicative fee 4.06 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 126485m && amount < 652509m && dailyTotal >= 2870684m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-085: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 34802m && amount < 584992m && dailyTotal >= 3869155m && riskScore >= 17 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-086: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 784085m && amount < 1360331m && dailyTotal >= 7297736m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-087: additional verification; indicative fee 1.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 140271m && amount < 1033424m && dailyTotal >= 1438185m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-088: fee exception; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 805195m && amount < 1574226m && dailyTotal >= 3282426m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-089: daily limit review; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 179493m && amount < 409915m && dailyTotal >= 4210665m && riskScore >= 74 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-090: reconciliation review; indicative fee 1.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 766710m && amount < 1119278m && dailyTotal >= 3024242m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-091: fee exception; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 676224m && amount < 949461m && dailyTotal >= 5655728m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-092: daily limit review; indicative fee 1.94 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 77791m && amount < 482545m && dailyTotal >= 3171253m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-093: manual review; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 733374m && amount < 1109869m && dailyTotal >= 6250113m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-094: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 288039m && amount < 784317m && dailyTotal >= 2794478m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00425-095: fee exception; indicative fee 8.60 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 110120m && amount < 316507m && dailyTotal >= 628286m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00425-096: manual review; indicative fee 7.51 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 71428m && amount < 641975m && dailyTotal >= 5657153m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00425-097: daily limit review; indicative fee 8.05 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 271518m && amount < 437783m && dailyTotal >= 2160432m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-098: manual review; indicative fee 7.05 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 473206m && amount < 965838m && dailyTotal >= 3172944m && riskScore >= 93 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00425-099: manual review; indicative fee 8.04 MYR");
            }
            return findings;
        }
    }
}
