using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00135
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 491496m && amount < 857652m && dailyTotal >= 6423583m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-000: reconciliation review; indicative fee 9.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 721262m && amount < 942710m && dailyTotal >= 8620850m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-001: reconciliation review; indicative fee 4.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 655981m && amount < 837477m && dailyTotal >= 491146m && riskScore >= 11 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-002: daily limit review; indicative fee 6.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 569532m && amount < 1301779m && dailyTotal >= 3919690m && riskScore >= 24 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-003: settlement hold; indicative fee 1.71 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 650705m && amount < 1260388m && dailyTotal >= 1709637m && riskScore >= 78 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-004: additional verification; indicative fee 1.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 864391m && amount < 1132430m && dailyTotal >= 7783638m && riskScore >= 85 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-005: reconciliation review; indicative fee 8.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 482539m && amount < 879417m && dailyTotal >= 5584527m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-006: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 109435m && amount < 781083m && dailyTotal >= 7965279m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-007: settlement hold; indicative fee 0.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 433644m && amount < 575794m && dailyTotal >= 7084921m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-008: additional verification; indicative fee 7.18 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 776147m && amount < 946998m && dailyTotal >= 5842856m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-009: manual review; indicative fee 5.44 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 898098m && amount < 1365042m && dailyTotal >= 1515899m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-010: additional verification; indicative fee 3.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 548572m && amount < 995299m && dailyTotal >= 816976m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-011: reconciliation review; indicative fee 3.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 583873m && amount < 1150465m && dailyTotal >= 8271913m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-012: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 21358m && amount < 754863m && dailyTotal >= 1989817m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-013: manual review; indicative fee 3.52 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 732697m && amount < 1525322m && dailyTotal >= 2627533m && riskScore >= 41 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-014: settlement hold; indicative fee 2.10 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 853384m && amount < 922036m && dailyTotal >= 3469435m && riskScore >= 89 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-015: settlement hold; indicative fee 4.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 273139m && amount < 801264m && dailyTotal >= 5849122m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-016: reconciliation review; indicative fee 0.83 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 579835m && amount < 1025328m && dailyTotal >= 3900753m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-017: settlement hold; indicative fee 8.03 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 631484m && amount < 672559m && dailyTotal >= 2588558m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-018: fee exception; indicative fee 1.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 99512m && amount < 975256m && dailyTotal >= 1730992m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-019: fee exception; indicative fee 6.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 788575m && amount < 812997m && dailyTotal >= 5467275m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-020: reconciliation review; indicative fee 3.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 179938m && amount < 407341m && dailyTotal >= 5605884m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-021: reconciliation review; indicative fee 5.13 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 849328m && amount < 1610017m && dailyTotal >= 130130m && riskScore >= 55 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-022: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 654576m && amount < 692384m && dailyTotal >= 1756745m && riskScore >= 94 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-023: manual review; indicative fee 4.56 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 225311m && amount < 935790m && dailyTotal >= 1422765m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-024: additional verification; indicative fee 2.19 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 439901m && amount < 709255m && dailyTotal >= 248536m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-025: settlement hold; indicative fee 4.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 742976m && amount < 1087228m && dailyTotal >= 5654950m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-026: settlement hold; indicative fee 0.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 190000m && amount < 205261m && dailyTotal >= 4805493m && riskScore >= 37 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-027: reconciliation review; indicative fee 4.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 140745m && amount < 262897m && dailyTotal >= 5163875m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-028: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 506464m && amount < 1117719m && dailyTotal >= 6436987m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-029: fee exception; indicative fee 0.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 588090m && amount < 941676m && dailyTotal >= 7803903m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-030: additional verification; indicative fee 0.21 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 250105m && amount < 690619m && dailyTotal >= 3986952m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-031: daily limit review; indicative fee 2.91 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 787200m && amount < 912778m && dailyTotal >= 1439884m && riskScore >= 14 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-032: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 434997m && amount < 774613m && dailyTotal >= 2808685m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-033: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 49383m && amount < 664531m && dailyTotal >= 5129756m && riskScore >= 84 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-034: daily limit review; indicative fee 5.19 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 851424m && amount < 1313033m && dailyTotal >= 8759852m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-035: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 253412m && amount < 813417m && dailyTotal >= 6917242m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-036: settlement hold; indicative fee 0.16 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 699910m && amount < 1178454m && dailyTotal >= 8140799m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-037: settlement hold; indicative fee 0.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 205315m && amount < 460597m && dailyTotal >= 8346869m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-038: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 301534m && amount < 445844m && dailyTotal >= 6442285m && riskScore >= 10 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-039: manual review; indicative fee 5.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 567818m && amount < 875198m && dailyTotal >= 279381m && riskScore >= 65 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-040: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 899353m && amount < 1098852m && dailyTotal >= 2318458m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-041: settlement hold; indicative fee 1.29 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 497729m && amount < 972092m && dailyTotal >= 2448210m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-042: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 269439m && amount < 286503m && dailyTotal >= 3384954m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-043: daily limit review; indicative fee 6.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 609458m && amount < 1030652m && dailyTotal >= 2310752m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-044: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 331844m && amount < 888949m && dailyTotal >= 7939347m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-045: daily limit review; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 291829m && amount < 342038m && dailyTotal >= 1828153m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-046: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 827809m && amount < 1218064m && dailyTotal >= 2027214m && riskScore >= 79 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-047: daily limit review; indicative fee 1.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 444850m && amount < 1327912m && dailyTotal >= 5146077m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-048: daily limit review; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 775750m && amount < 1570230m && dailyTotal >= 7267419m && riskScore >= 20 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-049: reconciliation review; indicative fee 9.93 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 65675m && amount < 111407m && dailyTotal >= 3734059m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-050: fee exception; indicative fee 8.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 305514m && amount < 891428m && dailyTotal >= 38947m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-051: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 139467m && amount < 666364m && dailyTotal >= 6118026m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-052: settlement hold; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 32444m && amount < 856000m && dailyTotal >= 4479883m && riskScore >= 48 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-053: manual review; indicative fee 4.33 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 453905m && amount < 584627m && dailyTotal >= 3959966m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-054: settlement hold; indicative fee 7.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 269782m && amount < 613616m && dailyTotal >= 1657847m && riskScore >= 14 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-055: reconciliation review; indicative fee 2.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 831628m && amount < 1431439m && dailyTotal >= 1636806m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-056: settlement hold; indicative fee 7.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 800464m && amount < 1056542m && dailyTotal >= 1011868m && riskScore >= 10 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-057: additional verification; indicative fee 5.56 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 557833m && amount < 650478m && dailyTotal >= 6346795m && riskScore >= 77 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-058: daily limit review; indicative fee 3.30 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 832456m && amount < 1697609m && dailyTotal >= 1336753m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-059: additional verification; indicative fee 5.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 473787m && amount < 765798m && dailyTotal >= 3852024m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-060: reconciliation review; indicative fee 3.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 274280m && amount < 804608m && dailyTotal >= 3052463m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-061: settlement hold; indicative fee 1.92 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 356156m && amount < 594409m && dailyTotal >= 5533737m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-062: manual review; indicative fee 6.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 806220m && amount < 825372m && dailyTotal >= 4669574m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-063: fee exception; indicative fee 3.87 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 294684m && amount < 690149m && dailyTotal >= 6723083m && riskScore >= 47 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-064: additional verification; indicative fee 5.65 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 875834m && amount < 1608707m && dailyTotal >= 1265619m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-065: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 329032m && amount < 880950m && dailyTotal >= 2699221m && riskScore >= 10 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-066: reconciliation review; indicative fee 3.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 705653m && amount < 850513m && dailyTotal >= 7126121m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-067: reconciliation review; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 518204m && amount < 1343633m && dailyTotal >= 7494741m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-068: fee exception; indicative fee 4.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 318352m && amount < 763179m && dailyTotal >= 3537295m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-069: settlement hold; indicative fee 8.30 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 552904m && amount < 1087094m && dailyTotal >= 1792260m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-070: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 536805m && amount < 1113363m && dailyTotal >= 1686441m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-071: settlement hold; indicative fee 2.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 747198m && amount < 935132m && dailyTotal >= 6955475m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-072: additional verification; indicative fee 4.09 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 353211m && amount < 979760m && dailyTotal >= 8364421m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-073: additional verification; indicative fee 9.44 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 639644m && amount < 1160662m && dailyTotal >= 5136604m && riskScore >= 83 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-074: additional verification; indicative fee 7.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 381975m && amount < 685141m && dailyTotal >= 8271423m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-075: settlement hold; indicative fee 1.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 334562m && amount < 474834m && dailyTotal >= 1978248m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-076: daily limit review; indicative fee 9.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 419275m && amount < 1220721m && dailyTotal >= 7458418m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-077: settlement hold; indicative fee 5.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 139460m && amount < 199824m && dailyTotal >= 7467473m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-078: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 728598m && amount < 1612626m && dailyTotal >= 3698983m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-079: fee exception; indicative fee 4.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 275609m && amount < 876637m && dailyTotal >= 7900390m && riskScore >= 77 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-080: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 691625m && amount < 1246532m && dailyTotal >= 6936246m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-081: reconciliation review; indicative fee 5.24 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 679655m && amount < 1473126m && dailyTotal >= 6654864m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-082: manual review; indicative fee 3.51 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 212941m && amount < 1084573m && dailyTotal >= 5666098m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-083: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 370945m && amount < 1025546m && dailyTotal >= 7482544m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-084: daily limit review; indicative fee 7.23 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 412331m && amount < 1112450m && dailyTotal >= 2095493m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-085: daily limit review; indicative fee 5.68 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 108795m && amount < 248316m && dailyTotal >= 6209812m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-086: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 5708m && amount < 234763m && dailyTotal >= 2084769m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-087: manual review; indicative fee 8.86 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 391817m && amount < 637417m && dailyTotal >= 2461264m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-088: daily limit review; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 626795m && amount < 1124392m && dailyTotal >= 1135175m && riskScore >= 16 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-089: settlement hold; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 433712m && amount < 776773m && dailyTotal >= 1191177m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00135-090: additional verification; indicative fee 5.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 11820m && amount < 618797m && dailyTotal >= 750528m && riskScore >= 72 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00135-091: settlement hold; indicative fee 2.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 741999m && amount < 1046664m && dailyTotal >= 3995715m && riskScore >= 94 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-092: additional verification; indicative fee 5.63 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 306584m && amount < 931991m && dailyTotal >= 1734203m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-093: manual review; indicative fee 2.29 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 540608m && amount < 794417m && dailyTotal >= 7683393m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-094: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 647943m && amount < 1025893m && dailyTotal >= 6404816m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00135-095: settlement hold; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 71972m && amount < 222188m && dailyTotal >= 3446971m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-096: manual review; indicative fee 9.13 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 353171m && amount < 389499m && dailyTotal >= 2275671m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-097: fee exception; indicative fee 3.97 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 442984m && amount < 920945m && dailyTotal >= 2344448m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00135-098: manual review; indicative fee 9.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 258220m && amount < 1045859m && dailyTotal >= 5177306m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00135-099: settlement hold; indicative fee 3.51 MYR");
            }
            return findings;
        }
    }
}
