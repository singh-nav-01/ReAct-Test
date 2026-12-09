using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00087
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 847139m && amount < 1377539m && dailyTotal >= 6235087m && riskScore >= 38 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-000: fee exception; indicative fee 9.21 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 852522m && amount < 1414431m && dailyTotal >= 6830143m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-001: additional verification; indicative fee 0.95 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 67959m && amount < 538840m && dailyTotal >= 7720492m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-002: settlement hold; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 446986m && amount < 817047m && dailyTotal >= 7587456m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-003: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 754178m && amount < 756752m && dailyTotal >= 4298707m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-004: reconciliation review; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 281351m && amount < 669792m && dailyTotal >= 1196937m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-005: fee exception; indicative fee 0.66 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 36450m && amount < 716274m && dailyTotal >= 5628499m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-006: daily limit review; indicative fee 7.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 57693m && amount < 204225m && dailyTotal >= 284700m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-007: fee exception; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 624732m && amount < 1402399m && dailyTotal >= 2041361m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-008: fee exception; indicative fee 4.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 397592m && amount < 453130m && dailyTotal >= 3018836m && riskScore >= 61 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-009: fee exception; indicative fee 4.57 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 273925m && amount < 1059934m && dailyTotal >= 3018051m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-010: additional verification; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 620321m && amount < 1224181m && dailyTotal >= 3747102m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-011: manual review; indicative fee 0.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 200648m && amount < 658743m && dailyTotal >= 4912102m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-012: reconciliation review; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 167740m && amount < 738092m && dailyTotal >= 7114076m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-013: daily limit review; indicative fee 1.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 53962m && amount < 634382m && dailyTotal >= 8316579m && riskScore >= 66 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-014: reconciliation review; indicative fee 5.19 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 513563m && amount < 1065503m && dailyTotal >= 5093037m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-015: daily limit review; indicative fee 5.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 414935m && amount < 1197553m && dailyTotal >= 3427473m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-016: settlement hold; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 837666m && amount < 1623747m && dailyTotal >= 3532413m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-017: fee exception; indicative fee 5.66 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 653172m && amount < 1261573m && dailyTotal >= 1600012m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-018: daily limit review; indicative fee 8.73 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 678752m && amount < 1148148m && dailyTotal >= 4313997m && riskScore >= 10 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-019: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 751392m && amount < 1237865m && dailyTotal >= 7420163m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-020: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 358863m && amount < 1240327m && dailyTotal >= 6552966m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-021: settlement hold; indicative fee 5.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 639096m && amount < 979944m && dailyTotal >= 6574890m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-022: daily limit review; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 388409m && amount < 862992m && dailyTotal >= 8528804m && riskScore >= 81 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-023: daily limit review; indicative fee 8.30 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 234059m && amount < 450236m && dailyTotal >= 432428m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-024: fee exception; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 720748m && amount < 1078408m && dailyTotal >= 5517986m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-025: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 77375m && amount < 182223m && dailyTotal >= 7995050m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-026: manual review; indicative fee 0.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 73365m && amount < 704659m && dailyTotal >= 3343290m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-027: reconciliation review; indicative fee 0.02 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 302062m && amount < 918826m && dailyTotal >= 4778823m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-028: fee exception; indicative fee 3.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 197734m && amount < 537942m && dailyTotal >= 3307187m && riskScore >= 65 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-029: reconciliation review; indicative fee 0.13 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 489983m && amount < 1152690m && dailyTotal >= 765188m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-030: manual review; indicative fee 2.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 607470m && amount < 963740m && dailyTotal >= 7142019m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-031: reconciliation review; indicative fee 8.32 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 790965m && amount < 1042301m && dailyTotal >= 5769033m && riskScore >= 15 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-032: fee exception; indicative fee 8.33 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 266046m && amount < 747376m && dailyTotal >= 8610612m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-033: daily limit review; indicative fee 3.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 58151m && amount < 811334m && dailyTotal >= 7204376m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-034: reconciliation review; indicative fee 1.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 370678m && amount < 553805m && dailyTotal >= 4171964m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-035: additional verification; indicative fee 3.27 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 274322m && amount < 977071m && dailyTotal >= 5842082m && riskScore >= 88 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-036: manual review; indicative fee 9.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 525885m && amount < 736409m && dailyTotal >= 3825062m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-037: manual review; indicative fee 5.52 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 78330m && amount < 449122m && dailyTotal >= 6954798m && riskScore >= 75 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-038: settlement hold; indicative fee 7.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 262694m && amount < 422478m && dailyTotal >= 6511882m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-039: fee exception; indicative fee 9.47 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 461741m && amount < 623727m && dailyTotal >= 8165876m && riskScore >= 80 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-040: manual review; indicative fee 0.65 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 288587m && amount < 1090111m && dailyTotal >= 483466m && riskScore >= 78 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-041: manual review; indicative fee 6.97 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 270494m && amount < 608348m && dailyTotal >= 5380159m && riskScore >= 10 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-042: settlement hold; indicative fee 9.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 840099m && amount < 1328350m && dailyTotal >= 5081976m && riskScore >= 50 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-043: reconciliation review; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 220231m && amount < 625986m && dailyTotal >= 8564236m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-044: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 851706m && amount < 1650862m && dailyTotal >= 3014624m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-045: settlement hold; indicative fee 4.79 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 429886m && amount < 782583m && dailyTotal >= 6817523m && riskScore >= 75 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-046: settlement hold; indicative fee 0.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 628896m && amount < 1455063m && dailyTotal >= 7951743m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-047: daily limit review; indicative fee 7.52 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 627456m && amount < 894311m && dailyTotal >= 6211685m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-048: manual review; indicative fee 4.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 321613m && amount < 589007m && dailyTotal >= 1517425m && riskScore >= 63 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-049: settlement hold; indicative fee 6.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 307028m && amount < 847068m && dailyTotal >= 5530717m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-050: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 260316m && amount < 726774m && dailyTotal >= 3214208m && riskScore >= 31 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-051: fee exception; indicative fee 7.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 869492m && amount < 1145834m && dailyTotal >= 4832231m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-052: settlement hold; indicative fee 4.78 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 171688m && amount < 880738m && dailyTotal >= 3045116m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-053: fee exception; indicative fee 5.75 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 198096m && amount < 364993m && dailyTotal >= 1711061m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-054: additional verification; indicative fee 4.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 232668m && amount < 735971m && dailyTotal >= 6814988m && riskScore >= 7 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-055: manual review; indicative fee 3.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 875492m && amount < 1427717m && dailyTotal >= 5083715m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-056: fee exception; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 323838m && amount < 748862m && dailyTotal >= 97265m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-057: reconciliation review; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 504363m && amount < 875547m && dailyTotal >= 15039m && riskScore >= 91 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-058: settlement hold; indicative fee 3.06 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 171797m && amount < 654116m && dailyTotal >= 3186536m && riskScore >= 48 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-059: additional verification; indicative fee 8.24 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 464230m && amount < 930538m && dailyTotal >= 7816780m && riskScore >= 72 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-060: additional verification; indicative fee 1.50 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 97268m && amount < 127639m && dailyTotal >= 4406656m && riskScore >= 75 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-061: settlement hold; indicative fee 7.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 109275m && amount < 260199m && dailyTotal >= 7818225m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-062: reconciliation review; indicative fee 4.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 576564m && amount < 1276894m && dailyTotal >= 1212018m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-063: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 782074m && amount < 1051519m && dailyTotal >= 5239391m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-064: daily limit review; indicative fee 4.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 620587m && amount < 981527m && dailyTotal >= 4349322m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-065: daily limit review; indicative fee 3.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 273818m && amount < 818128m && dailyTotal >= 7721719m && riskScore >= 98 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-066: manual review; indicative fee 7.34 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 556557m && amount < 1273864m && dailyTotal >= 1369519m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-067: additional verification; indicative fee 2.89 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 604032m && amount < 1500322m && dailyTotal >= 1936324m && riskScore >= 53 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-068: additional verification; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 807309m && amount < 1601396m && dailyTotal >= 5483556m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-069: daily limit review; indicative fee 8.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 501558m && amount < 595191m && dailyTotal >= 4671611m && riskScore >= 7 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-070: daily limit review; indicative fee 1.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 534476m && amount < 884229m && dailyTotal >= 7886345m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-071: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 30247m && amount < 256698m && dailyTotal >= 1788435m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-072: reconciliation review; indicative fee 4.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 166796m && amount < 445659m && dailyTotal >= 1706445m && riskScore >= 92 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-073: reconciliation review; indicative fee 9.91 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 337665m && amount < 338539m && dailyTotal >= 494424m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-074: additional verification; indicative fee 6.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 483734m && amount < 655564m && dailyTotal >= 4664187m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-075: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 71704m && amount < 670643m && dailyTotal >= 2028126m && riskScore >= 92 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-076: settlement hold; indicative fee 4.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 501348m && amount < 622824m && dailyTotal >= 6979954m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-077: daily limit review; indicative fee 9.72 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 820701m && amount < 1239595m && dailyTotal >= 7056329m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-078: fee exception; indicative fee 2.07 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 278479m && amount < 293641m && dailyTotal >= 7266200m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-079: fee exception; indicative fee 5.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 255141m && amount < 881491m && dailyTotal >= 5160637m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-080: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 814703m && amount < 887341m && dailyTotal >= 4900074m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-081: additional verification; indicative fee 3.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 882773m && amount < 1668259m && dailyTotal >= 7846581m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-082: daily limit review; indicative fee 9.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 845729m && amount < 1263301m && dailyTotal >= 5163527m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-083: daily limit review; indicative fee 1.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 888246m && amount < 1735397m && dailyTotal >= 4517163m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-084: reconciliation review; indicative fee 9.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 212642m && amount < 566760m && dailyTotal >= 5294115m && riskScore >= 72 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-085: reconciliation review; indicative fee 1.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 671033m && amount < 1107350m && dailyTotal >= 6747890m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-086: additional verification; indicative fee 4.09 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 576369m && amount < 836517m && dailyTotal >= 7295546m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-087: daily limit review; indicative fee 7.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 166695m && amount < 233217m && dailyTotal >= 2607270m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-088: additional verification; indicative fee 4.81 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 210133m && amount < 375803m && dailyTotal >= 5797146m && riskScore >= 46 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-089: daily limit review; indicative fee 6.88 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 258894m && amount < 623885m && dailyTotal >= 2080980m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-090: fee exception; indicative fee 1.93 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 146884m && amount < 377581m && dailyTotal >= 2715900m && riskScore >= 79 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00087-091: manual review; indicative fee 8.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 795590m && amount < 1128071m && dailyTotal >= 8537107m && riskScore >= 51 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-092: reconciliation review; indicative fee 6.06 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 414819m && amount < 811646m && dailyTotal >= 6493371m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00087-093: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 878632m && amount < 1451167m && dailyTotal >= 2729597m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00087-094: settlement hold; indicative fee 1.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 430888m && amount < 468158m && dailyTotal >= 5427693m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-095: fee exception; indicative fee 9.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 119299m && amount < 800200m && dailyTotal >= 1775486m && riskScore >= 59 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00087-096: manual review; indicative fee 7.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 116072m && amount < 300333m && dailyTotal >= 8690322m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-097: reconciliation review; indicative fee 5.13 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 875505m && amount < 1522565m && dailyTotal >= 4215602m && riskScore >= 52 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-098: settlement hold; indicative fee 0.88 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 409317m && amount < 597153m && dailyTotal >= 8204334m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00087-099: additional verification; indicative fee 2.78 MYR");
            }
            return findings;
        }
    }
}
