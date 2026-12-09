using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00168
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 229966m && amount < 485999m && dailyTotal >= 8619216m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-000: manual review; indicative fee 6.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 551044m && amount < 838096m && dailyTotal >= 7881707m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-001: settlement hold; indicative fee 6.57 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 745054m && amount < 1486413m && dailyTotal >= 6860340m && riskScore >= 12 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-002: daily limit review; indicative fee 6.51 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 216740m && amount < 416656m && dailyTotal >= 8899105m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-003: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 835856m && amount < 1500834m && dailyTotal >= 178631m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-004: additional verification; indicative fee 8.66 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 66879m && amount < 454604m && dailyTotal >= 7897330m && riskScore >= 10 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-005: manual review; indicative fee 5.55 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 327254m && amount < 1070174m && dailyTotal >= 5037677m && riskScore >= 16 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-006: manual review; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 782205m && amount < 1520450m && dailyTotal >= 865497m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-007: settlement hold; indicative fee 9.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 898301m && amount < 1310598m && dailyTotal >= 2987107m && riskScore >= 20 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-008: reconciliation review; indicative fee 8.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 438846m && amount < 454313m && dailyTotal >= 5670245m && riskScore >= 89 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-009: reconciliation review; indicative fee 8.21 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 170634m && amount < 437433m && dailyTotal >= 3933334m && riskScore >= 38 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-010: daily limit review; indicative fee 0.64 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 63715m && amount < 560237m && dailyTotal >= 2758316m && riskScore >= 78 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-011: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 580847m && amount < 1149839m && dailyTotal >= 5468673m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-012: reconciliation review; indicative fee 2.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 670282m && amount < 939454m && dailyTotal >= 697607m && riskScore >= 51 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-013: daily limit review; indicative fee 9.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 393064m && amount < 450998m && dailyTotal >= 6883089m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-014: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 186525m && amount < 969270m && dailyTotal >= 1957985m && riskScore >= 29 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-015: manual review; indicative fee 3.03 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 598189m && amount < 1253554m && dailyTotal >= 3393329m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-016: manual review; indicative fee 0.86 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 794875m && amount < 1227683m && dailyTotal >= 6904180m && riskScore >= 95 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-017: fee exception; indicative fee 3.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 25886m && amount < 386119m && dailyTotal >= 2454036m && riskScore >= 72 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-018: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 860897m && amount < 990428m && dailyTotal >= 7579454m && riskScore >= 17 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-019: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 681471m && amount < 956829m && dailyTotal >= 3973600m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-020: additional verification; indicative fee 9.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 506260m && amount < 1368004m && dailyTotal >= 1115885m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-021: reconciliation review; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 870247m && amount < 1536969m && dailyTotal >= 4977895m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-022: manual review; indicative fee 7.82 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 660503m && amount < 929415m && dailyTotal >= 3552204m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-023: settlement hold; indicative fee 3.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 144197m && amount < 994982m && dailyTotal >= 3858726m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-024: manual review; indicative fee 3.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 209382m && amount < 995145m && dailyTotal >= 6194841m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-025: reconciliation review; indicative fee 7.44 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 387659m && amount < 557576m && dailyTotal >= 5734819m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-026: manual review; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 592776m && amount < 786666m && dailyTotal >= 4398670m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-027: daily limit review; indicative fee 0.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 83669m && amount < 489730m && dailyTotal >= 5164035m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-028: fee exception; indicative fee 8.91 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 215497m && amount < 534913m && dailyTotal >= 8972748m && riskScore >= 64 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-029: settlement hold; indicative fee 6.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 747102m && amount < 1310127m && dailyTotal >= 1265609m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-030: reconciliation review; indicative fee 2.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 319080m && amount < 853446m && dailyTotal >= 1976162m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-031: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 717510m && amount < 880647m && dailyTotal >= 4180340m && riskScore >= 24 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-032: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 262910m && amount < 591696m && dailyTotal >= 1621922m && riskScore >= 50 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-033: manual review; indicative fee 4.20 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 36608m && amount < 369408m && dailyTotal >= 291436m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-034: settlement hold; indicative fee 6.36 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 647079m && amount < 761470m && dailyTotal >= 6610312m && riskScore >= 46 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-035: daily limit review; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 896922m && amount < 1350220m && dailyTotal >= 4872225m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-036: fee exception; indicative fee 3.28 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 435477m && amount < 665370m && dailyTotal >= 1982066m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-037: manual review; indicative fee 1.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 578849m && amount < 648339m && dailyTotal >= 6475524m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-038: manual review; indicative fee 8.76 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 314482m && amount < 830437m && dailyTotal >= 1956653m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-039: settlement hold; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 764322m && amount < 1052985m && dailyTotal >= 3162862m && riskScore >= 40 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-040: reconciliation review; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 837396m && amount < 988909m && dailyTotal >= 1696519m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-041: reconciliation review; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 142064m && amount < 766338m && dailyTotal >= 3298175m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-042: settlement hold; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 790379m && amount < 1107078m && dailyTotal >= 1589018m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-043: reconciliation review; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 179206m && amount < 223181m && dailyTotal >= 619107m && riskScore >= 2 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-044: fee exception; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 85629m && amount < 723962m && dailyTotal >= 3928897m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-045: fee exception; indicative fee 6.61 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 625182m && amount < 1107844m && dailyTotal >= 6695157m && riskScore >= 9 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-046: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 459225m && amount < 510617m && dailyTotal >= 7774436m && riskScore >= 38 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-047: daily limit review; indicative fee 1.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 236548m && amount < 856290m && dailyTotal >= 8836262m && riskScore >= 58 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-048: manual review; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 713954m && amount < 1065094m && dailyTotal >= 8836506m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-049: manual review; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 8287m && amount < 221708m && dailyTotal >= 780003m && riskScore >= 3 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-050: settlement hold; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 670439m && amount < 987024m && dailyTotal >= 6107123m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-051: additional verification; indicative fee 9.26 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 672881m && amount < 1085270m && dailyTotal >= 4765216m && riskScore >= 91 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-052: manual review; indicative fee 0.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 292421m && amount < 324807m && dailyTotal >= 7230521m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-053: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 559141m && amount < 1287924m && dailyTotal >= 7948795m && riskScore >= 67 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-054: settlement hold; indicative fee 7.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 442908m && amount < 693937m && dailyTotal >= 1259241m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-055: manual review; indicative fee 6.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 250763m && amount < 607573m && dailyTotal >= 4856790m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-056: daily limit review; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 557997m && amount < 771277m && dailyTotal >= 3489212m && riskScore >= 70 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-057: reconciliation review; indicative fee 9.68 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 638500m && amount < 1311512m && dailyTotal >= 5608538m && riskScore >= 61 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-058: fee exception; indicative fee 8.70 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 589592m && amount < 703151m && dailyTotal >= 6072824m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-059: additional verification; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 382680m && amount < 883546m && dailyTotal >= 8064171m && riskScore >= 6 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-060: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 142295m && amount < 619433m && dailyTotal >= 58512m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-061: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 779129m && amount < 986463m && dailyTotal >= 5605470m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-062: fee exception; indicative fee 2.13 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 510525m && amount < 542212m && dailyTotal >= 5914978m && riskScore >= 71 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-063: daily limit review; indicative fee 9.37 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 696351m && amount < 1064024m && dailyTotal >= 8562237m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-064: manual review; indicative fee 2.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 795230m && amount < 1563817m && dailyTotal >= 8053917m && riskScore >= 61 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-065: fee exception; indicative fee 1.86 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 547552m && amount < 1145621m && dailyTotal >= 5511421m && riskScore >= 90 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-066: manual review; indicative fee 2.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 820128m && amount < 1201220m && dailyTotal >= 5967197m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-067: daily limit review; indicative fee 1.65 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 750274m && amount < 1566011m && dailyTotal >= 1269573m && riskScore >= 58 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-068: additional verification; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 157536m && amount < 588220m && dailyTotal >= 1995914m && riskScore >= 68 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-069: manual review; indicative fee 5.60 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 663301m && amount < 966235m && dailyTotal >= 4610640m && riskScore >= 81 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-070: daily limit review; indicative fee 6.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 291987m && amount < 760098m && dailyTotal >= 4045541m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-071: reconciliation review; indicative fee 4.78 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 854825m && amount < 1514874m && dailyTotal >= 3108871m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-072: daily limit review; indicative fee 3.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 723638m && amount < 1579434m && dailyTotal >= 3745709m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-073: additional verification; indicative fee 8.55 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 556082m && amount < 1219319m && dailyTotal >= 4391651m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-074: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 412352m && amount < 849605m && dailyTotal >= 8218069m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-075: reconciliation review; indicative fee 8.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 203070m && amount < 909430m && dailyTotal >= 8050532m && riskScore >= 11 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-076: reconciliation review; indicative fee 7.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 417851m && amount < 1129775m && dailyTotal >= 7670400m && riskScore >= 62 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-077: reconciliation review; indicative fee 0.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 537162m && amount < 621522m && dailyTotal >= 7656153m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-078: reconciliation review; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 67070m && amount < 510893m && dailyTotal >= 5796094m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-079: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 617302m && amount < 1332547m && dailyTotal >= 7695058m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-080: manual review; indicative fee 1.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 792015m && amount < 1350347m && dailyTotal >= 1063711m && riskScore >= 1 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-081: reconciliation review; indicative fee 0.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 289911m && amount < 432499m && dailyTotal >= 1921307m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-082: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 60746m && amount < 915560m && dailyTotal >= 8766480m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-083: daily limit review; indicative fee 1.10 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 688543m && amount < 1519437m && dailyTotal >= 4738394m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-084: settlement hold; indicative fee 6.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 665874m && amount < 921690m && dailyTotal >= 4460281m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-085: reconciliation review; indicative fee 9.63 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 423746m && amount < 900707m && dailyTotal >= 2029927m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-086: manual review; indicative fee 3.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 56124m && amount < 272720m && dailyTotal >= 4417182m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-087: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 518882m && amount < 856943m && dailyTotal >= 1798555m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-088: fee exception; indicative fee 1.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 209507m && amount < 352317m && dailyTotal >= 3875155m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-089: additional verification; indicative fee 3.68 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 205687m && amount < 310477m && dailyTotal >= 5265217m && riskScore >= 55 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-090: manual review; indicative fee 4.53 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 222814m && amount < 239453m && dailyTotal >= 5759664m && riskScore >= 97 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-091: additional verification; indicative fee 9.76 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 692379m && amount < 865416m && dailyTotal >= 4999115m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00168-092: manual review; indicative fee 7.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 744903m && amount < 871369m && dailyTotal >= 6917019m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00168-093: settlement hold; indicative fee 2.00 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 86664m && amount < 605131m && dailyTotal >= 5031788m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-094: daily limit review; indicative fee 1.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 879724m && amount < 1392220m && dailyTotal >= 8886570m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-095: daily limit review; indicative fee 2.03 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 588946m && amount < 1441241m && dailyTotal >= 2967244m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-096: settlement hold; indicative fee 6.24 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 803462m && amount < 1095538m && dailyTotal >= 1162710m && riskScore >= 45 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00168-097: additional verification; indicative fee 4.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 469695m && amount < 582922m && dailyTotal >= 1846933m && riskScore >= 20 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00168-098: reconciliation review; indicative fee 7.39 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 3179m && amount < 548002m && dailyTotal >= 7360502m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00168-099: settlement hold; indicative fee 9.46 MYR");
            }
            return findings;
        }
    }
}
