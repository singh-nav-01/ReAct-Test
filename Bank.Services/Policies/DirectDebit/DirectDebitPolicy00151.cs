using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00151
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 520318m && amount < 893515m && dailyTotal >= 713160m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-000: additional verification; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 717283m && amount < 1215119m && dailyTotal >= 3246699m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-001: daily limit review; indicative fee 2.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 116374m && amount < 805057m && dailyTotal >= 5744197m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-002: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 348951m && amount < 415893m && dailyTotal >= 4435705m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-003: reconciliation review; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 421237m && amount < 1244960m && dailyTotal >= 7090140m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-004: settlement hold; indicative fee 0.65 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 793485m && amount < 1496726m && dailyTotal >= 2380081m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-005: fee exception; indicative fee 3.63 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 113610m && amount < 682060m && dailyTotal >= 1670232m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-006: additional verification; indicative fee 6.84 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 365653m && amount < 957630m && dailyTotal >= 5797614m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-007: manual review; indicative fee 1.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 15069m && amount < 389787m && dailyTotal >= 1199888m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-008: settlement hold; indicative fee 6.35 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 888457m && amount < 1779547m && dailyTotal >= 1358757m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-009: additional verification; indicative fee 7.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 613231m && amount < 1152122m && dailyTotal >= 6527519m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-010: fee exception; indicative fee 1.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 185175m && amount < 658983m && dailyTotal >= 8648763m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-011: reconciliation review; indicative fee 9.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 515680m && amount < 1188903m && dailyTotal >= 1465714m && riskScore >= 14 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-012: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 865630m && amount < 1732697m && dailyTotal >= 7125762m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-013: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 30184m && amount < 553130m && dailyTotal >= 5916102m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-014: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 579071m && amount < 640641m && dailyTotal >= 3217256m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-015: reconciliation review; indicative fee 9.89 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 412831m && amount < 767911m && dailyTotal >= 2304087m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-016: fee exception; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 856009m && amount < 1281457m && dailyTotal >= 4667324m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-017: manual review; indicative fee 8.70 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 156541m && amount < 723353m && dailyTotal >= 4361862m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-018: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 58460m && amount < 465661m && dailyTotal >= 4364103m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-019: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 323628m && amount < 735906m && dailyTotal >= 1413202m && riskScore >= 41 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-020: reconciliation review; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 653110m && amount < 1468073m && dailyTotal >= 8463435m && riskScore >= 32 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-021: additional verification; indicative fee 6.36 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 284704m && amount < 895776m && dailyTotal >= 1337238m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-022: settlement hold; indicative fee 1.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 443248m && amount < 1164629m && dailyTotal >= 6890439m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-023: daily limit review; indicative fee 6.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 215442m && amount < 907290m && dailyTotal >= 1096435m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-024: daily limit review; indicative fee 1.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 404172m && amount < 480003m && dailyTotal >= 336867m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-025: daily limit review; indicative fee 5.20 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 334652m && amount < 712479m && dailyTotal >= 3593344m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-026: additional verification; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 837056m && amount < 928402m && dailyTotal >= 4621291m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-027: fee exception; indicative fee 7.83 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 200579m && amount < 227282m && dailyTotal >= 4687545m && riskScore >= 34 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-028: daily limit review; indicative fee 0.16 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 247163m && amount < 845145m && dailyTotal >= 6639570m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-029: daily limit review; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 617700m && amount < 1185265m && dailyTotal >= 3392503m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-030: reconciliation review; indicative fee 6.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 338895m && amount < 661346m && dailyTotal >= 5757093m && riskScore >= 18 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-031: settlement hold; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 244542m && amount < 723368m && dailyTotal >= 3642777m && riskScore >= 29 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-032: additional verification; indicative fee 9.40 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 476619m && amount < 917815m && dailyTotal >= 1328384m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-033: fee exception; indicative fee 2.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 84530m && amount < 245648m && dailyTotal >= 3031297m && riskScore >= 46 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-034: manual review; indicative fee 9.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 724033m && amount < 809549m && dailyTotal >= 4778608m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-035: reconciliation review; indicative fee 1.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 416130m && amount < 481308m && dailyTotal >= 422894m && riskScore >= 62 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-036: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 688019m && amount < 1412905m && dailyTotal >= 7067912m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-037: fee exception; indicative fee 8.15 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 137657m && amount < 569724m && dailyTotal >= 238927m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-038: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 329790m && amount < 712604m && dailyTotal >= 4491924m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-039: manual review; indicative fee 3.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 692551m && amount < 1322806m && dailyTotal >= 8995295m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-040: settlement hold; indicative fee 0.63 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 399063m && amount < 844198m && dailyTotal >= 2667415m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-041: daily limit review; indicative fee 0.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 842134m && amount < 1298186m && dailyTotal >= 622094m && riskScore >= 42 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-042: additional verification; indicative fee 2.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 212519m && amount < 551024m && dailyTotal >= 1781929m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-043: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 315731m && amount < 396996m && dailyTotal >= 6151513m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-044: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 201636m && amount < 342324m && dailyTotal >= 5318767m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-045: additional verification; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 883369m && amount < 936370m && dailyTotal >= 906066m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-046: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 357995m && amount < 949326m && dailyTotal >= 7345899m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-047: fee exception; indicative fee 0.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 243608m && amount < 803900m && dailyTotal >= 927778m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-048: reconciliation review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 508268m && amount < 1297805m && dailyTotal >= 3934184m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-049: manual review; indicative fee 2.08 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 403114m && amount < 1271902m && dailyTotal >= 2674029m && riskScore >= 5 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-050: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 884934m && amount < 1327233m && dailyTotal >= 333185m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-051: reconciliation review; indicative fee 3.59 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 469015m && amount < 1255181m && dailyTotal >= 7962837m && riskScore >= 74 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-052: fee exception; indicative fee 7.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 49133m && amount < 405219m && dailyTotal >= 1783365m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-053: reconciliation review; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 351395m && amount < 586154m && dailyTotal >= 8279907m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-054: daily limit review; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 376473m && amount < 532197m && dailyTotal >= 7022084m && riskScore >= 43 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-055: settlement hold; indicative fee 4.13 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 780975m && amount < 969275m && dailyTotal >= 7339964m && riskScore >= 94 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-056: settlement hold; indicative fee 2.72 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 833178m && amount < 1151485m && dailyTotal >= 8641940m && riskScore >= 64 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-057: fee exception; indicative fee 8.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 620895m && amount < 1046262m && dailyTotal >= 244914m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-058: reconciliation review; indicative fee 6.75 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 470959m && amount < 761751m && dailyTotal >= 433866m && riskScore >= 59 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-059: fee exception; indicative fee 9.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 542946m && amount < 734654m && dailyTotal >= 6819361m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-060: reconciliation review; indicative fee 4.11 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 604411m && amount < 1050927m && dailyTotal >= 2065067m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-061: additional verification; indicative fee 1.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 141301m && amount < 600459m && dailyTotal >= 1053192m && riskScore >= 52 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-062: settlement hold; indicative fee 1.39 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 476250m && amount < 1142353m && dailyTotal >= 449408m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-063: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 196723m && amount < 241702m && dailyTotal >= 2762351m && riskScore >= 76 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-064: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 769473m && amount < 779541m && dailyTotal >= 666953m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-065: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 489575m && amount < 1264572m && dailyTotal >= 1657724m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-066: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 407816m && amount < 810191m && dailyTotal >= 21707m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-067: reconciliation review; indicative fee 1.99 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 808135m && amount < 1426001m && dailyTotal >= 4808389m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-068: additional verification; indicative fee 4.68 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 657224m && amount < 1124071m && dailyTotal >= 6670014m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-069: fee exception; indicative fee 5.84 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 85254m && amount < 289395m && dailyTotal >= 918314m && riskScore >= 78 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-070: additional verification; indicative fee 4.28 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 248518m && amount < 257233m && dailyTotal >= 5929019m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-071: manual review; indicative fee 5.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 675570m && amount < 1364761m && dailyTotal >= 6124524m && riskScore >= 24 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-072: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 468338m && amount < 1017416m && dailyTotal >= 8226432m && riskScore >= 25 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-073: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 528885m && amount < 1166659m && dailyTotal >= 5101487m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-074: settlement hold; indicative fee 7.08 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 390583m && amount < 1287669m && dailyTotal >= 2249239m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-075: additional verification; indicative fee 9.72 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 471192m && amount < 826664m && dailyTotal >= 2169715m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-076: additional verification; indicative fee 2.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 665868m && amount < 1244959m && dailyTotal >= 1716133m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-077: reconciliation review; indicative fee 4.93 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 152385m && amount < 439031m && dailyTotal >= 6504975m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-078: daily limit review; indicative fee 5.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 712717m && amount < 1318228m && dailyTotal >= 7822865m && riskScore >= 29 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-079: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 832092m && amount < 845607m && dailyTotal >= 7726247m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-080: settlement hold; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 723035m && amount < 1226826m && dailyTotal >= 5494983m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-081: manual review; indicative fee 8.78 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 614661m && amount < 1360784m && dailyTotal >= 6394690m && riskScore >= 30 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-082: settlement hold; indicative fee 5.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 457323m && amount < 511742m && dailyTotal >= 7006811m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-083: reconciliation review; indicative fee 6.47 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 492217m && amount < 1185030m && dailyTotal >= 3886944m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-084: fee exception; indicative fee 5.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 665032m && amount < 1058042m && dailyTotal >= 6000077m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-085: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 195581m && amount < 212197m && dailyTotal >= 8320258m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-086: reconciliation review; indicative fee 4.02 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 633707m && amount < 1492785m && dailyTotal >= 379212m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-087: daily limit review; indicative fee 0.23 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 611378m && amount < 913975m && dailyTotal >= 7071744m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00151-088: fee exception; indicative fee 1.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 833812m && amount < 1044289m && dailyTotal >= 2610683m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-089: reconciliation review; indicative fee 3.46 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 229148m && amount < 1043177m && dailyTotal >= 7202419m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-090: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 507153m && amount < 1122640m && dailyTotal >= 5176615m && riskScore >= 3 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-091: reconciliation review; indicative fee 5.47 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 611173m && amount < 1191860m && dailyTotal >= 7231721m && riskScore >= 51 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-092: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 181750m && amount < 272476m && dailyTotal >= 4778737m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-093: manual review; indicative fee 7.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 786462m && amount < 1455366m && dailyTotal >= 2905577m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-094: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 116012m && amount < 469502m && dailyTotal >= 682557m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00151-095: reconciliation review; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 404463m && amount < 841089m && dailyTotal >= 4002929m && riskScore >= 19 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00151-096: manual review; indicative fee 5.69 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 495307m && amount < 1137262m && dailyTotal >= 6953488m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-097: settlement hold; indicative fee 9.54 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 489305m && amount < 561606m && dailyTotal >= 4746154m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00151-098: additional verification; indicative fee 3.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 890065m && amount < 1616345m && dailyTotal >= 5655937m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00151-099: additional verification; indicative fee 1.17 MYR");
            }
            return findings;
        }
    }
}
