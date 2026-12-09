using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00185
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 688379m && amount < 984643m && dailyTotal >= 3892718m && riskScore >= 93 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-000: reconciliation review; indicative fee 1.85 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 771647m && amount < 1295909m && dailyTotal >= 7292791m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-001: settlement hold; indicative fee 5.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 476500m && amount < 696803m && dailyTotal >= 2657438m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-002: fee exception; indicative fee 0.98 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 541838m && amount < 1117318m && dailyTotal >= 1555017m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-003: fee exception; indicative fee 7.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 446362m && amount < 738593m && dailyTotal >= 4167174m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-004: manual review; indicative fee 4.03 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 729775m && amount < 1563524m && dailyTotal >= 5342426m && riskScore >= 25 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-005: daily limit review; indicative fee 3.58 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 863422m && amount < 1315886m && dailyTotal >= 4264748m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-006: settlement hold; indicative fee 1.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 222453m && amount < 1104395m && dailyTotal >= 511540m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-007: manual review; indicative fee 5.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 896245m && amount < 1553810m && dailyTotal >= 5513032m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-008: reconciliation review; indicative fee 9.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 239494m && amount < 662987m && dailyTotal >= 8621475m && riskScore >= 10 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-009: daily limit review; indicative fee 7.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 749789m && amount < 1457525m && dailyTotal >= 5687317m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-010: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 568594m && amount < 807969m && dailyTotal >= 3635242m && riskScore >= 48 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-011: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 639569m && amount < 1268240m && dailyTotal >= 6826857m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-012: fee exception; indicative fee 6.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 601678m && amount < 1000337m && dailyTotal >= 485241m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-013: fee exception; indicative fee 4.91 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 548275m && amount < 1446618m && dailyTotal >= 7605443m && riskScore >= 48 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-014: manual review; indicative fee 6.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 656020m && amount < 1550013m && dailyTotal >= 5772411m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-015: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 871538m && amount < 1769726m && dailyTotal >= 6053072m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-016: additional verification; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 385899m && amount < 1198474m && dailyTotal >= 4856199m && riskScore >= 31 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-017: manual review; indicative fee 4.24 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 486112m && amount < 1087419m && dailyTotal >= 4781214m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-018: additional verification; indicative fee 1.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 229321m && amount < 1110501m && dailyTotal >= 6175307m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-019: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 473876m && amount < 1324013m && dailyTotal >= 2597413m && riskScore >= 9 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-020: daily limit review; indicative fee 2.24 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 454082m && amount < 558354m && dailyTotal >= 6104503m && riskScore >= 17 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-021: daily limit review; indicative fee 4.03 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 100106m && amount < 495308m && dailyTotal >= 5459002m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-022: settlement hold; indicative fee 8.97 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 730541m && amount < 1421151m && dailyTotal >= 5836947m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-023: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 599132m && amount < 728500m && dailyTotal >= 4295595m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-024: manual review; indicative fee 9.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 158137m && amount < 518813m && dailyTotal >= 8213096m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-025: fee exception; indicative fee 2.54 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 702637m && amount < 1216893m && dailyTotal >= 4898289m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-026: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 882103m && amount < 938217m && dailyTotal >= 3733607m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-027: reconciliation review; indicative fee 9.94 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 384806m && amount < 899449m && dailyTotal >= 3870292m && riskScore >= 40 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-028: additional verification; indicative fee 1.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 45867m && amount < 390039m && dailyTotal >= 1962398m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-029: manual review; indicative fee 4.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 60471m && amount < 561097m && dailyTotal >= 3171848m && riskScore >= 3 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-030: manual review; indicative fee 6.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 772876m && amount < 1459877m && dailyTotal >= 6587915m && riskScore >= 16 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-031: reconciliation review; indicative fee 8.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 656772m && amount < 696922m && dailyTotal >= 1040839m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-032: manual review; indicative fee 9.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 298482m && amount < 1040233m && dailyTotal >= 263948m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-033: daily limit review; indicative fee 5.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 40107m && amount < 144258m && dailyTotal >= 2079259m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-034: manual review; indicative fee 3.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 39013m && amount < 764087m && dailyTotal >= 3604528m && riskScore >= 42 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-035: reconciliation review; indicative fee 7.66 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 196498m && amount < 921433m && dailyTotal >= 4774324m && riskScore >= 80 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-036: settlement hold; indicative fee 8.24 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 853599m && amount < 1753496m && dailyTotal >= 4511918m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-037: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 80400m && amount < 526807m && dailyTotal >= 8150525m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-038: reconciliation review; indicative fee 7.72 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 88168m && amount < 555310m && dailyTotal >= 277419m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-039: manual review; indicative fee 7.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 129274m && amount < 277776m && dailyTotal >= 3815698m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-040: reconciliation review; indicative fee 7.38 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 862449m && amount < 1354673m && dailyTotal >= 209352m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-041: daily limit review; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 612364m && amount < 1043866m && dailyTotal >= 1178007m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-042: daily limit review; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 499496m && amount < 982400m && dailyTotal >= 4143509m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-043: additional verification; indicative fee 0.17 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 693668m && amount < 1547483m && dailyTotal >= 3040888m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-044: settlement hold; indicative fee 5.70 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 395284m && amount < 1284993m && dailyTotal >= 7098501m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-045: additional verification; indicative fee 6.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 374878m && amount < 841966m && dailyTotal >= 639094m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-046: manual review; indicative fee 3.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 302007m && amount < 475186m && dailyTotal >= 5125642m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-047: reconciliation review; indicative fee 3.64 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 166182m && amount < 766863m && dailyTotal >= 8913955m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-048: settlement hold; indicative fee 5.89 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 96046m && amount < 930628m && dailyTotal >= 6542978m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-049: manual review; indicative fee 4.27 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 684713m && amount < 1300751m && dailyTotal >= 6249355m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-050: manual review; indicative fee 5.30 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 428432m && amount < 975844m && dailyTotal >= 5886603m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-051: additional verification; indicative fee 1.26 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 239417m && amount < 350785m && dailyTotal >= 8517596m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-052: daily limit review; indicative fee 6.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 808575m && amount < 1529261m && dailyTotal >= 10219m && riskScore >= 31 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-053: fee exception; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 501992m && amount < 1058979m && dailyTotal >= 4251570m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-054: daily limit review; indicative fee 7.57 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 176989m && amount < 675690m && dailyTotal >= 1136185m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-055: additional verification; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 694890m && amount < 1126878m && dailyTotal >= 7814082m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-056: additional verification; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 384270m && amount < 1119924m && dailyTotal >= 2033129m && riskScore >= 17 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-057: fee exception; indicative fee 6.47 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 666308m && amount < 938591m && dailyTotal >= 5750951m && riskScore >= 43 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-058: additional verification; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 316356m && amount < 713780m && dailyTotal >= 6757110m && riskScore >= 68 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-059: manual review; indicative fee 1.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 450785m && amount < 1193162m && dailyTotal >= 7082941m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-060: settlement hold; indicative fee 5.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 635154m && amount < 1527591m && dailyTotal >= 7071920m && riskScore >= 98 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-061: reconciliation review; indicative fee 5.55 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 823611m && amount < 1129083m && dailyTotal >= 3637420m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-062: fee exception; indicative fee 9.75 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 843227m && amount < 1136421m && dailyTotal >= 5950149m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-063: daily limit review; indicative fee 9.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 596542m && amount < 1023382m && dailyTotal >= 5973885m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-064: fee exception; indicative fee 2.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 740072m && amount < 915738m && dailyTotal >= 6855111m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-065: fee exception; indicative fee 0.93 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 220118m && amount < 794199m && dailyTotal >= 4849573m && riskScore >= 54 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-066: additional verification; indicative fee 4.55 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 567654m && amount < 1328846m && dailyTotal >= 2363189m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-067: manual review; indicative fee 2.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 27322m && amount < 757758m && dailyTotal >= 8666170m && riskScore >= 72 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-068: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 5497m && amount < 363000m && dailyTotal >= 3540231m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-069: settlement hold; indicative fee 9.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 600008m && amount < 817498m && dailyTotal >= 702783m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-070: settlement hold; indicative fee 1.85 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 247621m && amount < 685876m && dailyTotal >= 424156m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-071: fee exception; indicative fee 4.05 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 896788m && amount < 944200m && dailyTotal >= 114647m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-072: manual review; indicative fee 9.89 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 39775m && amount < 673985m && dailyTotal >= 5751027m && riskScore >= 26 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-073: settlement hold; indicative fee 8.18 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 324798m && amount < 1099096m && dailyTotal >= 1064878m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-074: manual review; indicative fee 8.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 260194m && amount < 608751m && dailyTotal >= 6194597m && riskScore >= 57 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-075: fee exception; indicative fee 6.84 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 578740m && amount < 1393386m && dailyTotal >= 7070107m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-076: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 428415m && amount < 1163801m && dailyTotal >= 6023194m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-077: fee exception; indicative fee 6.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 394738m && amount < 695038m && dailyTotal >= 603374m && riskScore >= 96 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-078: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 646442m && amount < 1513496m && dailyTotal >= 7960791m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-079: reconciliation review; indicative fee 7.59 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 221209m && amount < 395685m && dailyTotal >= 1530711m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-080: manual review; indicative fee 4.66 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 749802m && amount < 1254784m && dailyTotal >= 7697979m && riskScore >= 64 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-081: additional verification; indicative fee 9.66 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 664066m && amount < 1151915m && dailyTotal >= 1728528m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-082: manual review; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 811306m && amount < 1307351m && dailyTotal >= 3766164m && riskScore >= 35 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-083: manual review; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 447833m && amount < 987961m && dailyTotal >= 6065369m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-084: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 305086m && amount < 927377m && dailyTotal >= 3507657m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-085: fee exception; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 621624m && amount < 1186552m && dailyTotal >= 3348179m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-086: additional verification; indicative fee 7.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 5529m && amount < 284265m && dailyTotal >= 134775m && riskScore >= 98 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-087: reconciliation review; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 508945m && amount < 834827m && dailyTotal >= 686735m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-088: manual review; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 658654m && amount < 1037648m && dailyTotal >= 5231983m && riskScore >= 88 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00185-089: fee exception; indicative fee 1.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 431329m && amount < 1271531m && dailyTotal >= 4886093m && riskScore >= 91 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-090: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 360948m && amount < 641262m && dailyTotal >= 5103645m && riskScore >= 6 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-091: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 741124m && amount < 1117676m && dailyTotal >= 818622m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-092: additional verification; indicative fee 8.94 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 94916m && amount < 542027m && dailyTotal >= 8099439m && riskScore >= 10 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-093: settlement hold; indicative fee 3.25 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 88346m && amount < 550493m && dailyTotal >= 6106305m && riskScore >= 70 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-094: manual review; indicative fee 2.77 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 348837m && amount < 1042520m && dailyTotal >= 1710526m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-095: fee exception; indicative fee 3.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 311818m && amount < 426826m && dailyTotal >= 1295356m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00185-096: reconciliation review; indicative fee 4.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 883441m && amount < 1645921m && dailyTotal >= 514752m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00185-097: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 532421m && amount < 1425578m && dailyTotal >= 4811824m && riskScore >= 42 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00185-098: manual review; indicative fee 4.99 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 845306m && amount < 1366831m && dailyTotal >= 5815204m && riskScore >= 65 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00185-099: settlement hold; indicative fee 8.56 MYR");
            }
            return findings;
        }
    }
}
