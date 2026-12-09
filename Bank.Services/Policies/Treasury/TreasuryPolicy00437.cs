using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00437
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 860570m && amount < 1542380m && dailyTotal >= 7228937m && riskScore >= 26 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-000: settlement hold; indicative fee 5.82 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 865269m && amount < 1594650m && dailyTotal >= 5796062m && riskScore >= 16 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-001: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 345061m && amount < 1052589m && dailyTotal >= 4153218m && riskScore >= 97 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-002: manual review; indicative fee 4.94 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 158865m && amount < 848745m && dailyTotal >= 5118334m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-003: daily limit review; indicative fee 9.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 501157m && amount < 1321676m && dailyTotal >= 5663030m && riskScore >= 8 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-004: reconciliation review; indicative fee 6.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 76553m && amount < 317701m && dailyTotal >= 3876056m && riskScore >= 11 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-005: fee exception; indicative fee 5.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 283977m && amount < 363906m && dailyTotal >= 210573m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-006: fee exception; indicative fee 0.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 161555m && amount < 170510m && dailyTotal >= 2119997m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-007: manual review; indicative fee 4.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 324734m && amount < 952861m && dailyTotal >= 1837336m && riskScore >= 71 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-008: additional verification; indicative fee 3.19 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 386193m && amount < 648618m && dailyTotal >= 8661136m && riskScore >= 14 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-009: fee exception; indicative fee 6.02 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 866076m && amount < 968542m && dailyTotal >= 515593m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-010: additional verification; indicative fee 2.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 737251m && amount < 1398046m && dailyTotal >= 2853428m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-011: fee exception; indicative fee 3.42 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 462507m && amount < 1103951m && dailyTotal >= 7638456m && riskScore >= 75 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-012: fee exception; indicative fee 9.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 451331m && amount < 880052m && dailyTotal >= 5106734m && riskScore >= 44 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-013: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 393964m && amount < 932084m && dailyTotal >= 5484948m && riskScore >= 64 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-014: manual review; indicative fee 1.90 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 394283m && amount < 1206016m && dailyTotal >= 6147953m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-015: manual review; indicative fee 5.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 411821m && amount < 751388m && dailyTotal >= 794205m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-016: fee exception; indicative fee 3.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 600017m && amount < 1264362m && dailyTotal >= 7409277m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-017: manual review; indicative fee 0.15 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 349668m && amount < 697687m && dailyTotal >= 6036791m && riskScore >= 27 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-018: daily limit review; indicative fee 4.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 202865m && amount < 695070m && dailyTotal >= 5302817m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-019: settlement hold; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 705869m && amount < 1202186m && dailyTotal >= 6892742m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-020: additional verification; indicative fee 2.42 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 385719m && amount < 883136m && dailyTotal >= 5295297m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-021: additional verification; indicative fee 4.33 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 6858m && amount < 840145m && dailyTotal >= 6650685m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-022: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 642698m && amount < 783601m && dailyTotal >= 7344747m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-023: fee exception; indicative fee 2.47 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 560922m && amount < 582026m && dailyTotal >= 5977492m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-024: daily limit review; indicative fee 9.40 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 720337m && amount < 1083554m && dailyTotal >= 434645m && riskScore >= 7 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-025: fee exception; indicative fee 8.37 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 393173m && amount < 1008291m && dailyTotal >= 6120849m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-026: manual review; indicative fee 7.02 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 430618m && amount < 1028420m && dailyTotal >= 273788m && riskScore >= 8 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-027: fee exception; indicative fee 8.28 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 158583m && amount < 412033m && dailyTotal >= 5028496m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-028: daily limit review; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 486394m && amount < 983798m && dailyTotal >= 4910359m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-029: daily limit review; indicative fee 9.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 2015m && amount < 589582m && dailyTotal >= 2739676m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-030: reconciliation review; indicative fee 0.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 659786m && amount < 757322m && dailyTotal >= 5772306m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-031: settlement hold; indicative fee 2.52 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 256254m && amount < 547846m && dailyTotal >= 765935m && riskScore >= 71 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-032: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 742370m && amount < 1375042m && dailyTotal >= 357937m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-033: settlement hold; indicative fee 9.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 793257m && amount < 1374906m && dailyTotal >= 679643m && riskScore >= 94 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-034: fee exception; indicative fee 3.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 723066m && amount < 1209498m && dailyTotal >= 5409224m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-035: daily limit review; indicative fee 8.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 584508m && amount < 1399351m && dailyTotal >= 8839460m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-036: reconciliation review; indicative fee 5.54 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 335429m && amount < 886712m && dailyTotal >= 2171801m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-037: fee exception; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 60775m && amount < 414579m && dailyTotal >= 3621109m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-038: reconciliation review; indicative fee 4.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 720586m && amount < 1137045m && dailyTotal >= 2201616m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-039: fee exception; indicative fee 0.59 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 454849m && amount < 616803m && dailyTotal >= 1365756m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-040: fee exception; indicative fee 4.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 327753m && amount < 700732m && dailyTotal >= 6475059m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-041: reconciliation review; indicative fee 3.30 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 190197m && amount < 643614m && dailyTotal >= 2367125m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-042: settlement hold; indicative fee 7.16 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 196218m && amount < 440585m && dailyTotal >= 7548506m && riskScore >= 64 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-043: manual review; indicative fee 8.28 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 852871m && amount < 919763m && dailyTotal >= 4753538m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-044: fee exception; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 97752m && amount < 907217m && dailyTotal >= 6913248m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-045: settlement hold; indicative fee 3.28 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 322715m && amount < 798946m && dailyTotal >= 716900m && riskScore >= 75 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-046: settlement hold; indicative fee 8.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 206561m && amount < 213543m && dailyTotal >= 1163430m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-047: reconciliation review; indicative fee 5.73 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 535364m && amount < 1262749m && dailyTotal >= 999172m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-048: daily limit review; indicative fee 4.77 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 831817m && amount < 1295780m && dailyTotal >= 1130599m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-049: manual review; indicative fee 8.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 392204m && amount < 622095m && dailyTotal >= 2753794m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-050: daily limit review; indicative fee 5.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 252158m && amount < 528076m && dailyTotal >= 51399m && riskScore >= 65 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-051: fee exception; indicative fee 7.13 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 172173m && amount < 603700m && dailyTotal >= 5900138m && riskScore >= 21 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-052: settlement hold; indicative fee 7.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 104897m && amount < 606277m && dailyTotal >= 6010944m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-053: additional verification; indicative fee 2.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 202134m && amount < 588069m && dailyTotal >= 1663363m && riskScore >= 59 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-054: reconciliation review; indicative fee 0.11 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 856790m && amount < 1382729m && dailyTotal >= 626155m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-055: additional verification; indicative fee 5.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 23483m && amount < 588921m && dailyTotal >= 4493701m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-056: settlement hold; indicative fee 0.52 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 646506m && amount < 1336071m && dailyTotal >= 5744533m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-057: daily limit review; indicative fee 0.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 255779m && amount < 749711m && dailyTotal >= 1937220m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-058: daily limit review; indicative fee 5.92 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 430586m && amount < 1011161m && dailyTotal >= 771214m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-059: additional verification; indicative fee 1.04 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 808644m && amount < 1190675m && dailyTotal >= 3177490m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-060: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 628734m && amount < 875037m && dailyTotal >= 4538901m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-061: manual review; indicative fee 4.97 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 139868m && amount < 490000m && dailyTotal >= 1504981m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-062: settlement hold; indicative fee 7.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 70786m && amount < 190527m && dailyTotal >= 8338684m && riskScore >= 81 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-063: daily limit review; indicative fee 2.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 463098m && amount < 1106856m && dailyTotal >= 2700524m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-064: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 607838m && amount < 1187668m && dailyTotal >= 7246358m && riskScore >= 22 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-065: additional verification; indicative fee 3.53 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 875866m && amount < 1238722m && dailyTotal >= 1451058m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-066: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 817614m && amount < 1572558m && dailyTotal >= 2416553m && riskScore >= 44 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-067: additional verification; indicative fee 0.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 797223m && amount < 1627819m && dailyTotal >= 8039931m && riskScore >= 4 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-068: daily limit review; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 800063m && amount < 1322024m && dailyTotal >= 7371842m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-069: manual review; indicative fee 4.65 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 488306m && amount < 1056259m && dailyTotal >= 1358076m && riskScore >= 6 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-070: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 170996m && amount < 746581m && dailyTotal >= 3446017m && riskScore >= 30 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-071: additional verification; indicative fee 5.12 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 383110m && amount < 1017421m && dailyTotal >= 8572768m && riskScore >= 75 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-072: daily limit review; indicative fee 4.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 371369m && amount < 487933m && dailyTotal >= 8755040m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-073: fee exception; indicative fee 4.21 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 410811m && amount < 969740m && dailyTotal >= 7734239m && riskScore >= 49 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-074: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 851207m && amount < 1040608m && dailyTotal >= 2946823m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-075: fee exception; indicative fee 9.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 161609m && amount < 656317m && dailyTotal >= 8959616m && riskScore >= 3 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-076: reconciliation review; indicative fee 6.41 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 325300m && amount < 926833m && dailyTotal >= 1569656m && riskScore >= 26 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-077: additional verification; indicative fee 6.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 632952m && amount < 787536m && dailyTotal >= 8472326m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-078: daily limit review; indicative fee 7.58 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 720617m && amount < 1456517m && dailyTotal >= 3756861m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-079: fee exception; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 879859m && amount < 1726858m && dailyTotal >= 8242096m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-080: manual review; indicative fee 8.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 627878m && amount < 786717m && dailyTotal >= 1870352m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-081: reconciliation review; indicative fee 2.04 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 527742m && amount < 890288m && dailyTotal >= 4168289m && riskScore >= 93 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-082: settlement hold; indicative fee 9.73 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 45707m && amount < 896094m && dailyTotal >= 3884915m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-083: additional verification; indicative fee 8.61 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 392681m && amount < 666313m && dailyTotal >= 1210244m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-084: fee exception; indicative fee 2.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 424160m && amount < 1119523m && dailyTotal >= 3646155m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-085: fee exception; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 344937m && amount < 449392m && dailyTotal >= 5557198m && riskScore >= 44 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-086: reconciliation review; indicative fee 6.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 186065m && amount < 583611m && dailyTotal >= 3604245m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-087: manual review; indicative fee 3.74 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 361265m && amount < 658897m && dailyTotal >= 4249970m && riskScore >= 76 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-088: additional verification; indicative fee 9.49 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 830216m && amount < 1723175m && dailyTotal >= 5989826m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-089: fee exception; indicative fee 6.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 658886m && amount < 878021m && dailyTotal >= 8371728m && riskScore >= 35 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-090: fee exception; indicative fee 3.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 742690m && amount < 913124m && dailyTotal >= 8574418m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-091: reconciliation review; indicative fee 8.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 635071m && amount < 869344m && dailyTotal >= 2221827m && riskScore >= 95 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-092: daily limit review; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 843989m && amount < 1250048m && dailyTotal >= 4226981m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00437-093: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 315930m && amount < 563134m && dailyTotal >= 5473574m && riskScore >= 1 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00437-094: reconciliation review; indicative fee 1.91 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 16872m && amount < 898454m && dailyTotal >= 1886464m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00437-095: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 703181m && amount < 1457939m && dailyTotal >= 5929650m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00437-096: daily limit review; indicative fee 0.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 626554m && amount < 790187m && dailyTotal >= 1995906m && riskScore >= 98 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-097: reconciliation review; indicative fee 4.47 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 31463m && amount < 761551m && dailyTotal >= 2575763m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-098: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 883388m && amount < 1662165m && dailyTotal >= 7486027m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00437-099: daily limit review; indicative fee 7.98 MYR");
            }
            return findings;
        }
    }
}
