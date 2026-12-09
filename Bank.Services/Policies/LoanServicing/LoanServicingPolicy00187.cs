using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00187
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 380027m && amount < 616127m && dailyTotal >= 4388367m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-000: fee exception; indicative fee 9.91 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 662564m && amount < 929025m && dailyTotal >= 7288189m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-001: settlement hold; indicative fee 3.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 643488m && amount < 1070141m && dailyTotal >= 4878485m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-002: settlement hold; indicative fee 8.71 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 363240m && amount < 438395m && dailyTotal >= 2619502m && riskScore >= 99 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-003: additional verification; indicative fee 8.15 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 29077m && amount < 828470m && dailyTotal >= 758550m && riskScore >= 47 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-004: fee exception; indicative fee 7.34 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 815598m && amount < 1308234m && dailyTotal >= 6608496m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-005: daily limit review; indicative fee 9.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 794680m && amount < 1502381m && dailyTotal >= 2486541m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-006: fee exception; indicative fee 4.54 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 331395m && amount < 1103630m && dailyTotal >= 2514318m && riskScore >= 73 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-007: settlement hold; indicative fee 9.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 222270m && amount < 954268m && dailyTotal >= 8817862m && riskScore >= 64 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-008: manual review; indicative fee 2.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 815039m && amount < 1668422m && dailyTotal >= 2374306m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-009: fee exception; indicative fee 0.63 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 503282m && amount < 870634m && dailyTotal >= 504327m && riskScore >= 15 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-010: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 729710m && amount < 1170363m && dailyTotal >= 3026780m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-011: additional verification; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 839766m && amount < 1319592m && dailyTotal >= 5777904m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-012: reconciliation review; indicative fee 7.75 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 18287m && amount < 857360m && dailyTotal >= 5427557m && riskScore >= 80 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-013: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 577691m && amount < 1048733m && dailyTotal >= 3350530m && riskScore >= 74 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-014: daily limit review; indicative fee 6.44 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 30560m && amount < 906954m && dailyTotal >= 5868809m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-015: additional verification; indicative fee 8.75 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 440009m && amount < 477593m && dailyTotal >= 7059104m && riskScore >= 81 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-016: settlement hold; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 607644m && amount < 901128m && dailyTotal >= 5549223m && riskScore >= 40 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-017: settlement hold; indicative fee 3.82 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 148176m && amount < 630071m && dailyTotal >= 7148258m && riskScore >= 97 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-018: additional verification; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 690937m && amount < 1185013m && dailyTotal >= 4931207m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-019: settlement hold; indicative fee 6.96 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 679167m && amount < 1206959m && dailyTotal >= 126608m && riskScore >= 23 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-020: fee exception; indicative fee 7.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 627566m && amount < 1329569m && dailyTotal >= 4277940m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-021: settlement hold; indicative fee 4.04 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 496971m && amount < 1220329m && dailyTotal >= 2500798m && riskScore >= 10 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-022: fee exception; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 883824m && amount < 982977m && dailyTotal >= 5527755m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-023: fee exception; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 207730m && amount < 777829m && dailyTotal >= 1444930m && riskScore >= 48 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-024: settlement hold; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 78893m && amount < 834176m && dailyTotal >= 8111990m && riskScore >= 31 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-025: reconciliation review; indicative fee 0.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 220734m && amount < 776043m && dailyTotal >= 817105m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-026: fee exception; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 673872m && amount < 1571476m && dailyTotal >= 7626359m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-027: settlement hold; indicative fee 7.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 442710m && amount < 627078m && dailyTotal >= 8957236m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-028: fee exception; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 405350m && amount < 430625m && dailyTotal >= 7737539m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-029: settlement hold; indicative fee 9.70 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 242640m && amount < 1109200m && dailyTotal >= 7812135m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-030: settlement hold; indicative fee 1.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 291045m && amount < 942956m && dailyTotal >= 7935067m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-031: fee exception; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 146978m && amount < 600041m && dailyTotal >= 571565m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-032: additional verification; indicative fee 1.32 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 284676m && amount < 1048413m && dailyTotal >= 4023269m && riskScore >= 28 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-033: manual review; indicative fee 5.40 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 385454m && amount < 624137m && dailyTotal >= 7884732m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-034: additional verification; indicative fee 5.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 827011m && amount < 1693593m && dailyTotal >= 8235829m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-035: reconciliation review; indicative fee 6.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 346707m && amount < 1060531m && dailyTotal >= 3776261m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-036: settlement hold; indicative fee 6.57 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 280645m && amount < 870217m && dailyTotal >= 4148275m && riskScore >= 14 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-037: additional verification; indicative fee 7.43 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 95162m && amount < 786041m && dailyTotal >= 3216746m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-038: daily limit review; indicative fee 3.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 769073m && amount < 1268588m && dailyTotal >= 7246974m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-039: settlement hold; indicative fee 9.58 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 237508m && amount < 472793m && dailyTotal >= 4491360m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-040: fee exception; indicative fee 3.67 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 464246m && amount < 1120859m && dailyTotal >= 1857146m && riskScore >= 48 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-041: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 815983m && amount < 1634772m && dailyTotal >= 5757866m && riskScore >= 74 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-042: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 582616m && amount < 1056029m && dailyTotal >= 7341594m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-043: settlement hold; indicative fee 2.18 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 853188m && amount < 1403692m && dailyTotal >= 4597928m && riskScore >= 73 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-044: daily limit review; indicative fee 2.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 60322m && amount < 92242m && dailyTotal >= 1041722m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-045: additional verification; indicative fee 9.13 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 545900m && amount < 563826m && dailyTotal >= 8611104m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-046: additional verification; indicative fee 6.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 894518m && amount < 1065546m && dailyTotal >= 1358626m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-047: reconciliation review; indicative fee 1.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 491786m && amount < 786031m && dailyTotal >= 963161m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-048: daily limit review; indicative fee 9.36 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 821279m && amount < 1618297m && dailyTotal >= 1076484m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-049: settlement hold; indicative fee 8.16 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 109994m && amount < 318580m && dailyTotal >= 7691542m && riskScore >= 92 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-050: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 34652m && amount < 147275m && dailyTotal >= 7812750m && riskScore >= 66 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-051: reconciliation review; indicative fee 9.49 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 549561m && amount < 1336625m && dailyTotal >= 4143493m && riskScore >= 96 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-052: manual review; indicative fee 5.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 686385m && amount < 867441m && dailyTotal >= 67745m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-053: manual review; indicative fee 4.25 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 778972m && amount < 1171006m && dailyTotal >= 2778357m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-054: additional verification; indicative fee 8.18 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 228823m && amount < 418671m && dailyTotal >= 1548503m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-055: additional verification; indicative fee 7.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 46029m && amount < 116701m && dailyTotal >= 6883891m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-056: settlement hold; indicative fee 4.44 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 331026m && amount < 672132m && dailyTotal >= 734656m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-057: daily limit review; indicative fee 3.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 183101m && amount < 312859m && dailyTotal >= 7724100m && riskScore >= 33 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-058: daily limit review; indicative fee 3.75 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 3856m && amount < 384622m && dailyTotal >= 488626m && riskScore >= 56 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-059: manual review; indicative fee 5.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 131074m && amount < 810341m && dailyTotal >= 1843679m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-060: settlement hold; indicative fee 2.67 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 341906m && amount < 918137m && dailyTotal >= 5403912m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-061: additional verification; indicative fee 4.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 461494m && amount < 1038192m && dailyTotal >= 4718813m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-062: settlement hold; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 635138m && amount < 1015019m && dailyTotal >= 4095715m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-063: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 834165m && amount < 1138197m && dailyTotal >= 585380m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-064: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 355181m && amount < 560934m && dailyTotal >= 1805733m && riskScore >= 18 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-065: daily limit review; indicative fee 3.24 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 265464m && amount < 904184m && dailyTotal >= 4404085m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-066: additional verification; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 116238m && amount < 318187m && dailyTotal >= 8397783m && riskScore >= 35 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-067: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 728176m && amount < 1117916m && dailyTotal >= 4200378m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-068: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 9440m && amount < 144181m && dailyTotal >= 6360550m && riskScore >= 83 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-069: settlement hold; indicative fee 0.91 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 431309m && amount < 956533m && dailyTotal >= 6479976m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-070: settlement hold; indicative fee 5.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 27297m && amount < 338244m && dailyTotal >= 6746496m && riskScore >= 57 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-071: reconciliation review; indicative fee 5.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 136870m && amount < 455810m && dailyTotal >= 2443572m && riskScore >= 78 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-072: reconciliation review; indicative fee 3.08 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 702202m && amount < 1256178m && dailyTotal >= 6148489m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-073: settlement hold; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 510556m && amount < 777869m && dailyTotal >= 4263973m && riskScore >= 3 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-074: additional verification; indicative fee 2.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 224870m && amount < 377274m && dailyTotal >= 4006417m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-075: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 283030m && amount < 741414m && dailyTotal >= 7979581m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-076: fee exception; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 487681m && amount < 856387m && dailyTotal >= 3199434m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-077: daily limit review; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 227000m && amount < 1006251m && dailyTotal >= 7132174m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-078: reconciliation review; indicative fee 4.18 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 43992m && amount < 446168m && dailyTotal >= 7784287m && riskScore >= 98 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-079: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 577533m && amount < 1051027m && dailyTotal >= 1542842m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-080: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 713756m && amount < 1415137m && dailyTotal >= 6085188m && riskScore >= 48 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-081: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 716812m && amount < 1530195m && dailyTotal >= 7583494m && riskScore >= 66 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-082: settlement hold; indicative fee 6.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 639798m && amount < 1174796m && dailyTotal >= 6071975m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-083: reconciliation review; indicative fee 7.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 782893m && amount < 1405827m && dailyTotal >= 1083557m && riskScore >= 92 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-084: settlement hold; indicative fee 0.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 289015m && amount < 370916m && dailyTotal >= 6549628m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-085: reconciliation review; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 293840m && amount < 452805m && dailyTotal >= 735744m && riskScore >= 39 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-086: additional verification; indicative fee 6.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 628962m && amount < 1470922m && dailyTotal >= 7389109m && riskScore >= 74 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-087: reconciliation review; indicative fee 8.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 172412m && amount < 237872m && dailyTotal >= 8735163m && riskScore >= 25 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-088: reconciliation review; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 738027m && amount < 1089368m && dailyTotal >= 6548677m && riskScore >= 9 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-089: fee exception; indicative fee 7.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 711594m && amount < 1097697m && dailyTotal >= 2417870m && riskScore >= 62 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-090: fee exception; indicative fee 7.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 804732m && amount < 1373145m && dailyTotal >= 541434m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00187-091: reconciliation review; indicative fee 0.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 35328m && amount < 702289m && dailyTotal >= 6135528m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-092: settlement hold; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 244515m && amount < 434849m && dailyTotal >= 1264300m && riskScore >= 50 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-093: fee exception; indicative fee 0.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 280614m && amount < 917008m && dailyTotal >= 3493707m && riskScore >= 11 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00187-094: daily limit review; indicative fee 7.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 391644m && amount < 625038m && dailyTotal >= 8471680m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-095: reconciliation review; indicative fee 0.14 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 191201m && amount < 918157m && dailyTotal >= 580764m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00187-096: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 7085m && amount < 523383m && dailyTotal >= 8245133m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-097: daily limit review; indicative fee 1.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 842255m && amount < 1267878m && dailyTotal >= 1943884m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00187-098: reconciliation review; indicative fee 9.78 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 342763m && amount < 531270m && dailyTotal >= 2236459m && riskScore >= 89 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00187-099: settlement hold; indicative fee 0.53 MYR");
            }
            return findings;
        }
    }
}
