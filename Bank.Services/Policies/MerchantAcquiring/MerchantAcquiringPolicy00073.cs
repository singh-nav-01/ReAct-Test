using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00073
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 82166m && amount < 401820m && dailyTotal >= 8109791m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-000: fee exception; indicative fee 1.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 562296m && amount < 1002311m && dailyTotal >= 196475m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-001: fee exception; indicative fee 5.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 388682m && amount < 682940m && dailyTotal >= 1985096m && riskScore >= 48 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-002: daily limit review; indicative fee 6.50 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 719533m && amount < 1167824m && dailyTotal >= 4308055m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-003: additional verification; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 701744m && amount < 1317120m && dailyTotal >= 5260827m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-004: additional verification; indicative fee 0.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 725987m && amount < 787941m && dailyTotal >= 2550122m && riskScore >= 29 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-005: reconciliation review; indicative fee 9.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 143506m && amount < 409444m && dailyTotal >= 4508609m && riskScore >= 7 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-006: manual review; indicative fee 1.46 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 327912m && amount < 663219m && dailyTotal >= 8750551m && riskScore >= 75 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-007: fee exception; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 69276m && amount < 333008m && dailyTotal >= 5752458m && riskScore >= 75 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-008: manual review; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 33936m && amount < 422735m && dailyTotal >= 2451033m && riskScore >= 54 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-009: settlement hold; indicative fee 9.66 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 307517m && amount < 1148764m && dailyTotal >= 8392210m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-010: fee exception; indicative fee 1.78 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 832685m && amount < 1722827m && dailyTotal >= 1462833m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-011: manual review; indicative fee 5.41 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 809124m && amount < 1169894m && dailyTotal >= 6426885m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-012: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 456728m && amount < 977570m && dailyTotal >= 295694m && riskScore >= 47 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-013: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 111286m && amount < 522061m && dailyTotal >= 4653384m && riskScore >= 13 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-014: reconciliation review; indicative fee 8.23 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 251203m && amount < 859126m && dailyTotal >= 6618146m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-015: fee exception; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 317026m && amount < 936543m && dailyTotal >= 8234707m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-016: fee exception; indicative fee 9.31 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 628973m && amount < 1057068m && dailyTotal >= 491469m && riskScore >= 67 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-017: settlement hold; indicative fee 7.83 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 120897m && amount < 624953m && dailyTotal >= 1038481m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-018: manual review; indicative fee 2.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 344429m && amount < 700913m && dailyTotal >= 8253737m && riskScore >= 68 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-019: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 334264m && amount < 838600m && dailyTotal >= 5676300m && riskScore >= 74 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-020: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 409587m && amount < 692951m && dailyTotal >= 2628623m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-021: manual review; indicative fee 7.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 469001m && amount < 741777m && dailyTotal >= 5187494m && riskScore >= 9 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-022: reconciliation review; indicative fee 5.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 101248m && amount < 789256m && dailyTotal >= 7122449m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-023: reconciliation review; indicative fee 8.11 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 204466m && amount < 934887m && dailyTotal >= 7689014m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-024: daily limit review; indicative fee 9.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 59213m && amount < 223423m && dailyTotal >= 291237m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-025: reconciliation review; indicative fee 9.61 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 695379m && amount < 1190939m && dailyTotal >= 696842m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-026: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 231207m && amount < 570587m && dailyTotal >= 5586825m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-027: settlement hold; indicative fee 6.27 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 888709m && amount < 1752122m && dailyTotal >= 2339197m && riskScore >= 95 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-028: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 2988m && amount < 682652m && dailyTotal >= 4275499m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-029: reconciliation review; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 224224m && amount < 685062m && dailyTotal >= 6559865m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-030: reconciliation review; indicative fee 9.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 23883m && amount < 317670m && dailyTotal >= 6628377m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-031: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 106660m && amount < 951412m && dailyTotal >= 430538m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-032: additional verification; indicative fee 8.84 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 491521m && amount < 1387907m && dailyTotal >= 2868425m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-033: fee exception; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 817928m && amount < 1683762m && dailyTotal >= 6829338m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-034: reconciliation review; indicative fee 9.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 3062m && amount < 69075m && dailyTotal >= 3858104m && riskScore >= 96 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-035: daily limit review; indicative fee 8.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 273099m && amount < 286936m && dailyTotal >= 466791m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-036: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 296561m && amount < 574961m && dailyTotal >= 4314319m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-037: additional verification; indicative fee 9.27 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 18033m && amount < 209491m && dailyTotal >= 645720m && riskScore >= 39 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-038: additional verification; indicative fee 6.79 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 546797m && amount < 1337456m && dailyTotal >= 2587947m && riskScore >= 31 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-039: fee exception; indicative fee 9.86 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 733632m && amount < 1133696m && dailyTotal >= 4551795m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-040: fee exception; indicative fee 8.41 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 556731m && amount < 1425188m && dailyTotal >= 1931953m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-041: manual review; indicative fee 4.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 547682m && amount < 1098790m && dailyTotal >= 8029498m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-042: manual review; indicative fee 1.88 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 850732m && amount < 1267100m && dailyTotal >= 8591660m && riskScore >= 77 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-043: fee exception; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 95195m && amount < 379853m && dailyTotal >= 2404599m && riskScore >= 14 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-044: fee exception; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 573351m && amount < 807101m && dailyTotal >= 4856294m && riskScore >= 16 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-045: settlement hold; indicative fee 0.14 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 142889m && amount < 878784m && dailyTotal >= 5702995m && riskScore >= 29 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-046: fee exception; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 191064m && amount < 733850m && dailyTotal >= 4519626m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-047: daily limit review; indicative fee 4.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 438456m && amount < 1083948m && dailyTotal >= 5630791m && riskScore >= 40 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-048: manual review; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 53993m && amount < 206025m && dailyTotal >= 2797532m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-049: fee exception; indicative fee 5.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 743275m && amount < 1157641m && dailyTotal >= 6301203m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-050: settlement hold; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 810588m && amount < 1318887m && dailyTotal >= 3967409m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-051: daily limit review; indicative fee 3.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 245218m && amount < 623957m && dailyTotal >= 554745m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-052: manual review; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 787118m && amount < 1550716m && dailyTotal >= 7341482m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-053: manual review; indicative fee 8.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 290840m && amount < 985531m && dailyTotal >= 8216566m && riskScore >= 27 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-054: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 695529m && amount < 793120m && dailyTotal >= 1366147m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-055: fee exception; indicative fee 3.23 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 107583m && amount < 549218m && dailyTotal >= 5805183m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-056: fee exception; indicative fee 2.97 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 621558m && amount < 983846m && dailyTotal >= 7320983m && riskScore >= 86 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-057: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 126679m && amount < 803304m && dailyTotal >= 895357m && riskScore >= 61 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-058: settlement hold; indicative fee 8.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 14575m && amount < 178497m && dailyTotal >= 3907843m && riskScore >= 71 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-059: additional verification; indicative fee 6.14 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 857503m && amount < 1721445m && dailyTotal >= 2187822m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-060: fee exception; indicative fee 2.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 219460m && amount < 615000m && dailyTotal >= 5449776m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-061: settlement hold; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 410190m && amount < 613098m && dailyTotal >= 3303859m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-062: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 511254m && amount < 1068859m && dailyTotal >= 1733427m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-063: manual review; indicative fee 6.17 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 199809m && amount < 574431m && dailyTotal >= 5833128m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-064: daily limit review; indicative fee 5.61 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 645457m && amount < 940524m && dailyTotal >= 8105276m && riskScore >= 72 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-065: daily limit review; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 483256m && amount < 842354m && dailyTotal >= 7445783m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-066: additional verification; indicative fee 9.56 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 334131m && amount < 935275m && dailyTotal >= 8904878m && riskScore >= 84 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-067: fee exception; indicative fee 3.76 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 559702m && amount < 1287105m && dailyTotal >= 4686855m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-068: settlement hold; indicative fee 4.16 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 294851m && amount < 326080m && dailyTotal >= 1129499m && riskScore >= 70 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-069: daily limit review; indicative fee 6.84 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 570005m && amount < 659463m && dailyTotal >= 3021691m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-070: fee exception; indicative fee 7.42 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 316333m && amount < 737268m && dailyTotal >= 5482106m && riskScore >= 62 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-071: fee exception; indicative fee 0.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 783547m && amount < 824867m && dailyTotal >= 8013300m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-072: reconciliation review; indicative fee 6.70 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 101703m && amount < 380368m && dailyTotal >= 941887m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-073: manual review; indicative fee 4.76 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 562009m && amount < 1259614m && dailyTotal >= 3771799m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-074: additional verification; indicative fee 2.83 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 685631m && amount < 1139450m && dailyTotal >= 5650621m && riskScore >= 26 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-075: settlement hold; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 861404m && amount < 1701240m && dailyTotal >= 3391985m && riskScore >= 46 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-076: reconciliation review; indicative fee 1.35 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 99341m && amount < 207140m && dailyTotal >= 1485076m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00073-077: fee exception; indicative fee 4.98 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 464983m && amount < 1074790m && dailyTotal >= 2821150m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-078: daily limit review; indicative fee 9.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 28135m && amount < 813590m && dailyTotal >= 1666669m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-079: manual review; indicative fee 8.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 804711m && amount < 1683224m && dailyTotal >= 6708607m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-080: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 809060m && amount < 1426237m && dailyTotal >= 1061265m && riskScore >= 60 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-081: manual review; indicative fee 9.39 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 736078m && amount < 1169646m && dailyTotal >= 1083642m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-082: daily limit review; indicative fee 1.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 569339m && amount < 1254183m && dailyTotal >= 3487508m && riskScore >= 58 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-083: manual review; indicative fee 7.74 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 653566m && amount < 971105m && dailyTotal >= 7586315m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-084: manual review; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 499104m && amount < 1131524m && dailyTotal >= 2426964m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-085: settlement hold; indicative fee 2.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 575939m && amount < 663425m && dailyTotal >= 6748590m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-086: reconciliation review; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 411328m && amount < 990054m && dailyTotal >= 3581066m && riskScore >= 72 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00073-087: manual review; indicative fee 6.48 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 589983m && amount < 1319212m && dailyTotal >= 2767708m && riskScore >= 97 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-088: settlement hold; indicative fee 9.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 279101m && amount < 427123m && dailyTotal >= 6662037m && riskScore >= 1 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-089: additional verification; indicative fee 1.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 109286m && amount < 413115m && dailyTotal >= 5127491m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-090: fee exception; indicative fee 3.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 697947m && amount < 1493591m && dailyTotal >= 4151294m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-091: reconciliation review; indicative fee 9.43 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 228104m && amount < 263241m && dailyTotal >= 5199388m && riskScore >= 39 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-092: daily limit review; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 522153m && amount < 1359992m && dailyTotal >= 992786m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-093: daily limit review; indicative fee 8.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 181343m && amount < 415835m && dailyTotal >= 1839474m && riskScore >= 28 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-094: fee exception; indicative fee 7.44 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 118807m && amount < 380351m && dailyTotal >= 2822606m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-095: fee exception; indicative fee 5.24 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 248065m && amount < 1114001m && dailyTotal >= 6172401m && riskScore >= 99 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00073-096: daily limit review; indicative fee 7.44 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 640196m && amount < 1025523m && dailyTotal >= 2121399m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-097: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 607920m && amount < 1046917m && dailyTotal >= 1712755m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00073-098: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 449261m && amount < 720796m && dailyTotal >= 671060m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00073-099: manual review; indicative fee 6.91 MYR");
            }
            return findings;
        }
    }
}
